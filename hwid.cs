// HardwareIdGenerator.cs
using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace LicensingClient
{
    public class HardwareIdGenerator
    {
        public static string GenerateHardwareId()
        {
            try
            {
                string cpuId = GetCpuId();
                string diskId = GetDiskId();
                string motherboardId = GetMotherboardId();
                
                string combined = $"{cpuId}|{diskId}|{motherboardId}";
                string hardwareId = ComputeSha256Hash(combined);
                
                return hardwareId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la génération du HWiD: {ex.Message}");
                return GenerateFallbackId();
            }
        }
        
        private static string GetCpuId()
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj["ProcessorId"]?.ToString() ?? "UNKNOWN_CPU";
                }
            }
            return "UNKNOWN_CPU";
        }
        
        private static string GetDiskId()
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE Index=0"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj["SerialNumber"]?.ToString()?.Trim() ?? "UNKNOWN_DISK";
                }
            }
            return "UNKNOWN_DISK";
        }
        
        private static string GetMotherboardId()
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj["SerialNumber"]?.ToString() ?? "UNKNOWN_MB";
                }
            }
            return "UNKNOWN_MB";
        }
        
        private static string ComputeSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash).Replace("/", "_").Replace("+", "-");
            }
        }
        
        private static string GenerateFallbackId()
        {
            string machineName = Environment.MachineName;
            string userName = Environment.UserName;
            string combined = $"{machineName}|{userName}|{Environment.OSVersion}";
            return ComputeSha256Hash(combined);
        }
        
        public static void Main()
        {
            string hardwareId = GenerateHardwareId();
            Console.WriteLine($"Hardware ID: {hardwareId}");
            Console.WriteLine("\nCopiez cet ID et envoyez-le pour obtenir votre licence.");
        }
    }
}