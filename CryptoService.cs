using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace kursach
{
    public static class CryptoService
    {
        public static byte[] GenerateSalt()
        {
            return RandomNumberGenerator.GetBytes(16);
        }

        public static byte[] GetKey(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        public static string Encrypt(string text, string password, byte[] salt)
        {
            byte[] key = GetKey(password, salt);

            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.GenerateIV();

            using MemoryStream ms = new MemoryStream();

            ms.Write(salt, 0, salt.Length);
            ms.Write(aes.IV, 0, aes.IV.Length);

            using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using StreamWriter sw = new StreamWriter(cs, Encoding.UTF8);

            sw.Write(text);
            sw.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string encryptedText, string password)
        {
            byte[] fullData = Convert.FromBase64String(encryptedText);

            byte[] salt = new byte[16];
            byte[] iv = new byte[16];

            Array.Copy(fullData, 0, salt, 0, salt.Length);
            Array.Copy(fullData, 16, iv, 0, iv.Length);

            byte[] key = GetKey(password, salt);

            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.IV = iv;

            using MemoryStream ms = new MemoryStream(fullData, 32, fullData.Length - 32);
            using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs, Encoding.UTF8);

            return sr.ReadToEnd();
        }
    }
}