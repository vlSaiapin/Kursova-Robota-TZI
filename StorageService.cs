using System.Text.Json;

namespace kursach
{
    public static class StorageService
    {
        private static string filePath = "passwords.dat";

        public static void Save(string masterPassword)
        {
            string json = JsonSerializer.Serialize(AppData.Records);
            string encrypted = CryptoService.Encrypt(json, masterPassword);

            File.WriteAllText(filePath, encrypted);
        }

        public static List<PasswordRecord>? Load(string masterPassword)
        {
            if (!File.Exists(filePath))
            {
                return new List<PasswordRecord>();
            }

            try
            {
                string encrypted = File.ReadAllText(filePath);
                string json = CryptoService.Decrypt(encrypted, masterPassword);

                return JsonSerializer.Deserialize<List<PasswordRecord>>(json);
            }
            catch
            {
                MessageBox.Show("Неправильний пароль!");
                return null;
            }
        }

        public static void DeleteStorage()
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}