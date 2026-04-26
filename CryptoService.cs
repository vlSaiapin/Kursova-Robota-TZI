using System.Security.Cryptography;
using System.Text;

namespace kursach
{
    public static class CryptoService
    {
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("kursach_salt_2026");

        public static byte[] GetKey(string password)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                Salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        public static string Encrypt(string text, string password)
        {
            byte[] key = GetKey(password);

            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = key;
            aes.GenerateIV();

            using MemoryStream ms = new MemoryStream();

            ms.Write(aes.IV, 0, aes.IV.Length);

            using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using StreamWriter sw = new StreamWriter(cs);

            sw.Write(text);
            sw.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string encryptedText, string password)
        {
            byte[] fullData = Convert.FromBase64String(encryptedText);
            byte[] key = GetKey(password);

            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = key;

            byte[] iv = new byte[16];
            Array.Copy(fullData, 0, iv, 0, iv.Length);
            aes.IV = iv;

            using MemoryStream ms = new MemoryStream(fullData, 16, fullData.Length - 16);
            using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
    }
}