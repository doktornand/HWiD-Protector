// LicenseKeyGenerator.cs
using System;
using System.Security.Cryptography;
using System.Text;

namespace LicenseGenerator
{
    public class LicenseKeyGenerator
    {
        private const string SecretKey = "VOTRE_CLE_SECRETE_ICI_CHANGEZ_LA"; // À personnaliser
        
        public static string GenerateLicenseKey(string hardwareId, DateTime expirationDate, string productVersion)
        {
            try
            {
                string dataToSign = $"{hardwareId}|{expirationDate:yyyyMMdd}|{productVersion}";
                string signature = ComputeHmacSha256(dataToSign, SecretKey);
                
                string licenseData = $"{hardwareId.Substring(0, 16)}|{expirationDate:yyyyMMdd}|{productVersion}|{signature.Substring(0, 32)}";
                string licenseKey = Convert.ToBase64String(Encoding.UTF8.GetBytes(licenseData))
                    .Replace("/", "_")
                    .Replace("+", "-")
                    .TrimEnd('=');
                
                return licenseKey;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur de génération: {ex.Message}");
                return string.Empty;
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
        
        public static void ValidateLicenseFormat(string licenseKey)
        {
            try
            {
                string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(licenseKey.Replace("_", "/").Replace("-", "+") + "=="));
                string[] parts = decoded.Split('|');
                
                if (parts.Length != 4)
                    throw new Exception("Format de licence invalide");
                
                Console.WriteLine("Format de licence valide");
                Console.WriteLine($"Hardware ID (partiel): {parts[0]}");
                Console.WriteLine($"Date expiration: {parts[1]}");
                Console.WriteLine($"Version produit: {parts[2]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Format invalide: {ex.Message}");
            }
        }
        
        public static void Main()
        {
            Console.WriteLine("=== GÉNÉRATEUR DE LICENCE ===");
            Console.Write("Hardware ID client: ");
            string hardwareId = Console.ReadLine();
            
            Console.Write("Date expiration (AAAA-MM-JJ): ");
            DateTime expirationDate = DateTime.Parse(Console.ReadLine());
            
            Console.Write("Version du produit: ");
            string version = Console.ReadLine();
            
            string licenseKey = GenerateLicenseKey(hardwareId, expirationDate, version);
            
            if (!string.IsNullOrEmpty(licenseKey))
            {
                Console.WriteLine($"\n=== CLÉ DE LICENCE ===");
                Console.WriteLine(licenseKey);
                Console.WriteLine("\n=== INFORMATIONS ===");
                ValidateLicenseFormat(licenseKey);
            }
        }
    }
}