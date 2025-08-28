using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ReaderFormForEDS.Storage;

namespace ReaderFormForEDS.Writers
{
    public class JsonWriter : IWriter
    {
        private MainMenuForm _mainForm;

        public JsonWriter(MainMenuForm mainForm)
        {
            _mainForm = mainForm;
        }
        public void Save(Entry entry, string selectedDepartment, string path)
        {
            if (!IsDirectoryWritable(Path.GetDirectoryName(path)!))
            {
                MessageBox.Show("Нет связи с сервером.");
                return;
            }

            Dictionary<string, List<Entry>> entriesByDepartment = new();

            // Чтение и расшифровка существующего JSON
            if (File.Exists(path))
            {
                try
                {
                    string encryptedJson = File.ReadAllText(path);
                    //1111111 - пароль для расшифровки
                    string decryptedJson = Decrypt(encryptedJson, "1111111");

                    entriesByDepartment = JsonSerializer.Deserialize<Dictionary<string, List<Entry>>>(decryptedJson)
                                          ?? new Dictionary<string, List<Entry>>();
                }
                catch
                {
                    entriesByDepartment = new Dictionary<string, List<Entry>>();
                }
            }

            // Добавление новой записи
            if (!entriesByDepartment.ContainsKey(selectedDepartment))
                entriesByDepartment[selectedDepartment] = new List<Entry>();

            entriesByDepartment[selectedDepartment].Add(entry);

            // Сериализация
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string newJson = JsonSerializer.Serialize(entriesByDepartment, options);
            //1111111 - пароль для зашифровки
            string encrypted = Encrypt(newJson, "1111111");

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, encrypted);
        }

        public void Save(Dictionary<string, List<Entry>> data, string path)
        {
            if (!IsDirectoryWritable(Path.GetDirectoryName(path)!))
            {
                MessageBox.Show("Нет связи с сервером.");
                return;
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string json = JsonSerializer.Serialize(data, options);
            //1111111 - пароль для зашифровки
            string encrypted = Encrypt(json, "1111111");

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, encrypted);
        }

        public void Update(string path, string selectedDept, Dictionary<string, List<Entry>> data)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден.");
                return;
            }

            try
            {
                string encryptedJson = File.ReadAllText(path);
                //1111111 - пароль для расшифровки
                string decryptedJson = Decrypt(encryptedJson, "1111111");

                var snapshot = JsonSerializer.Deserialize<Dictionary<string, List<Entry>>>(decryptedJson);

                if (snapshot != null && snapshot.ContainsKey(selectedDept))
                {
                    data[selectedDept] = snapshot[selectedDept];

                    _mainForm.DepartmentChanged(null, null);
                    MessageBox.Show("Таблица успешно обновлена.");
                }
                else
                {
                    MessageBox.Show("Подразделение не найдено в файле.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при расшифровке или чтении файла: " + ex.Message);
            }
        }


        private string Encrypt(string plainText, string password)
        {
            byte[] key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(password));
            byte[] iv = new byte[16]; 

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            using var encryptor = aes.CreateEncryptor();
            byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            return Convert.ToBase64String(encryptedBytes);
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

        private bool IsDirectoryWritable(string path)
        {
            try
            {
                string testFile = Path.Combine(path, "test.tmp");
                File.WriteAllText(testFile, "test");
                File.Delete(testFile);
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}

