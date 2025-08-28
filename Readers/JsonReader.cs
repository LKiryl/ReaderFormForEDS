using ReaderFormForEDS.Storage;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ReaderFormForEDS.Readers
{
    public class JsonReader : IReaderFile
    {
        public Dictionary<string, List<Entry>> Read(string path)
        {
            Dictionary<string, List<Entry>> data = new();

            if (File.Exists(path))
            {
                try
                {
                    string encryptedJson = File.ReadAllText(path);
                    //1111111 - пароль для расшифровки
                    string decryptedJson = Decrypt(encryptedJson, "1111111");

                    data = JsonSerializer.Deserialize<Dictionary<string, List<Entry>>>(decryptedJson)
                           ?? new Dictionary<string, List<Entry>>();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении зашифрованного файла: " + ex.Message);
                }
            }

            return data;
        }

        public void CheckingNewEntries(Dictionary<string, List<Entry>> data)
        {
            if (!File.Exists("last_snapshot.json")) return;

            var oldJson = File.ReadAllText("last_snapshot.json");
            var oldSnapshot = JsonSerializer.Deserialize<List<DepartmentSnapshot>>(oldJson);
            var currentSnapshot = GetCurrentSnapshot(data);

            var messages = new List<string>();

            foreach (var currentDept in currentSnapshot)
            {
                var oldDept = oldSnapshot?.FirstOrDefault(d => d.Name == currentDept.Name);
                if (oldDept == null)
                {
                    messages.Add($"Появилось новое отделение: {currentDept.Name}\n");
                    var newEntries = currentDept.EntryNames.Except(currentDept.EntryNames);
                    foreach (var entry in newEntries)
                    {
                        messages.Add($"В {currentDept.Name} появилась новая запись: {entry}\n");
                    }
                }
                else
                {
                    var newEntries = currentDept.EntryNames.Except(oldDept.EntryNames);
                    foreach (var entry in newEntries)
                    {
                        messages.Add($"В {currentDept.Name} появилась новая запись: {entry}\n");
                    }
                }
            }

            if (messages.Any())
            {
                var fullMessage = string.Join(Environment.NewLine, messages);
                MessageBox.Show(fullMessage, "Обновления", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public List<DepartmentSnapshot> GetCurrentSnapshot(Dictionary<string, List<Entry>> data)
        {

            var snapshot = new List<DepartmentSnapshot>();
            foreach (var dept in data)
            {
                snapshot.Add(new DepartmentSnapshot
                {
                    Name = dept.Key,
                    EntryNames = dept.Value.Select(e => e.SecondName).ToList()
                });
            }
            return snapshot;
        }

        private string Decrypt(string encryptedText, string password)
        {
            byte[] key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(password));
            byte[] iv = new byte[16]; 

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
            byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            return Encoding.UTF8.GetString(decryptedBytes);
        }

    }
}
