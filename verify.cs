// LicenseValidator.cs
using System;
using System.Security.Cryptography;
using System.Text;

namespace LicenseValidator
{
    public class LicenseValidator
    {
        private const string SecretKey = "VOTRE_CLE_SECRETE_ICI_CHANGEZ_LA"; // Doit correspondre au générateur
        
        public enum ValidationResult
        {
            Valid,
            InvalidHardwareId,
            ExpiredLicense,
            InvalidFormat,
            TamperedLicense
        }
        
        public static ValidationResult ValidateLicense(string licenseKey, string currentHardwareId)
        {
            try
            {
                // Décoder la licence
                string decoded;
                try
                {
                    string base64Key = licenseKey.Replace("_", "/").Replace("-", "+");
                    while (base64Key.Length % 4 != 0) base64Key += "=";
                    decoded = Encoding.UTF8.GetString(Convert.FromBase64String(base64Key));
                }
                catch
                {
                    return ValidationResult.InvalidFormat;
                }
                
                string[] parts = decoded.Split('|');
                if (parts.Length != 4)
                    return ValidationResult.InvalidFormat;
                
                string storedHwidPartial = parts[0];
                string expirationDateStr = parts[1];
                string productVersion = parts[2];
                string storedSignature = parts[3];
                
                // Vérifier l'expiration
                if (DateTime.TryParseExact(expirationDateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime expirationDate))
                {
                    if (DateTime.Now > expirationDate)
                        return ValidationResult.ExpiredLicense;
                }
                
                // Vérifier l'intégrité de la licence
                string expectedData = $"{currentHardwareId}|{expirationDateStr}|{productVersion}";
                string expectedSignature = ComputeHmacSha256(expectedData, SecretKey).Substring(0, 32);
                
                if (storedSignature != expectedSignature)
                    return ValidationResult.TamperedLicense;
                
                // Vérifier que le HWID partiel correspond
                if (!currentHardwareId.StartsWith(storedHwidPartial))
                    return ValidationResult.InvalidHardwareId;
                
                return ValidationResult.Valid;
            }
            catch
            {
                return ValidationResult.InvalidFormat;
            }
        }
        
        private static string ComputeHmacSha256(string data, string key)
        {
            using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }
        
        public static void Main()
        {
            Console.WriteLine("=== VÉRIFICATEUR DE LICENCE ===");
            
            // Générer le HWID actuel
            string currentHardwareId = HardwareIdGenerator.GenerateHardwareId();
            Console.WriteLine($"HWID actuel: {currentHardwareId}");
            
            Console.Write("\nEntrez votre clé de licence: ");
            string licenseKey = Console.ReadLine();
            
            ValidationResult result = ValidateLicense(licenseKey, currentHardwareId);
            
            Console.WriteLine($"\n=== RÉSULTAT: {result} ===");
            
            switch (result)
            {
                case ValidationResult.Valid:
                    Console.WriteLine("✓ Licence valide ! L'application peut démarrer.");
                    break;
                case ValidationResult.InvalidHardwareId:
                    Console.WriteLine("✗ Cette licence ne correspond pas à cet ordinateur.");
                    break;
                case ValidationResult.ExpiredLicense:
                    Console.WriteLine("✗ Licence expirée.");
                    break;
                case ValidationResult.InvalidFormat:
                    Console.WriteLine("✗ Format de licence invalide.");
                    break;
                case ValidationResult.TamperedLicense:
                    Console.WriteLine("✗ Licence altérée ou corrompue.");
                    break;
            }
        }
    }
    
    // Copier la classe HardwareIdGenerator ici (du premier programme)
    public class HardwareIdGenerator
    {
        // ... (même code que dans le premier programme)
        public static string GenerateHardwareId()
        {
            // Copier l'implémentation complète du premier programme
            return "DEMO_HWID_12345";
        }
    }
}