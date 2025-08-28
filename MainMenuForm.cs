using ReaderFormForEDS.Readers;
using ReaderFormForEDS.Storage;
using ReaderFormForEDS.UI;
using ReaderFormForEDS.Writers;
using System.Data;
using System.Text.Json;

namespace ReaderFormForEDS
{
    public partial class MainMenuForm: Form
    {
        private ComboBox _departmentBox;
        private DataGridView _entryGrid;
        private IReaderFile _reader;
        private IWriter _writer;
        private DepartmentController _departmentController;
        private Dictionary<string, List<Entry>> _data = new();
        //путь к JSON файлу
        private string _jsonPath = @"data.json";
        private List<Entry> _currentEntries;
        public MainMenuForm()
        {
            _reader = new JsonReader();
            _writer = new JsonWriter(this);
            _departmentController = new DepartmentController();
            InitializeComponent();
            _data = _reader.Read(_jsonPath);
            InitializeUI();
        }


        private void InitializeUI()
        {
            byte[] iconBytes = Properties.Resources.AppIcon;
            using (MemoryStream ms = new MemoryStream(iconBytes))
            {
                Icon = new Icon(ms);
            }
            Text = "Главное меню";
            Size = new Size(1000, 700);
            BackColor = Color.Honeydew;

            _departmentBox = new HintComboBox
            {
                Location = new Point(20, 20),
                Width = 800,
                HintText = "Выберите подразделение..."
            };
            
            var departments =  _data.Keys.ToList();
            departments.Sort();
            departments.Insert(0, "Выберите подразделение...");
            _departmentBox.DataSource = departments;
            
            _departmentBox.SelectedIndexChanged += DepartmentChanged;
            
            Controls.Add(_departmentBox);
            _departmentBox.CreateControl();
            _departmentBox.SelectedIndex = 0;

            _entryGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(800, 600),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            _entryGrid.CellDoubleClick += EntrySelected;

            var refreshButton = new Button
            {
                Text = "Обновить таблицу",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(830, 60),
                Size = new Size(140, 40),
                BackColor = Color.PaleGreen
            };
            refreshButton.Click += RefreshTable;

            var deleteButton = new Button
            {
                Text = "Удалить выбранную строку",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(830, 110),
                Size = new Size(140, 40),
                BackColor = Color.IndianRed
            };
            deleteButton.Click += DeleteSelectedEntry;
            
            this.Controls.Add(_entryGrid);
            this.Controls.Add(refreshButton);
            this.Controls.Add(deleteButton);
            

            _reader.CheckingNewEntries(_data);

            FormClosing += MainMenuForm_FormClosing;
        }

        public void DepartmentChanged(object sender, EventArgs e)
        {
            string selectedDept = _departmentBox.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selectedDept) || !_data.ContainsKey(selectedDept))
            {
                _entryGrid.DataSource = null;
                return;
            }

            _currentEntries = _departmentController
                .GetEntries(selectedDept, _data);
            _entryGrid.DataSource = _currentEntries
                .OrderBy(x => x.SecondName)
                .Select(x => new {
                    Фамилия = x.SecondName,
                    Имя = x.Name,
                    Отчество = x.Patronymic
                })
                .ToList();
        }

        private void EntrySelected(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var selectedDept = _departmentBox.SelectedItem.ToString();
            var entry = _currentEntries[e.RowIndex];

            var detailsForm = new EntryDetailsForm(entry);
            detailsForm.ShowDialog();

            if (detailsForm.WasEdited)
            {
                // Обновляем таблицу
                DepartmentChanged(null, null);

                // Перезаписываем данные в JSON
                _writer.Save(_data, _jsonPath);
            }
        }

        private void RefreshTable(object sender, EventArgs e)
        {
            var selectedDept = _departmentBox.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedDept)) return;

            try
            {
               _writer.Update(_jsonPath, selectedDept, _data);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message);
            }
        }

        private void DeleteSelectedEntry(object sender, EventArgs e)
        {
            if (_entryGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите одну или несколько строк для удаления.");
                return;
            }

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранные строки?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes) return;

            var selectedDept = _departmentBox.SelectedItem.ToString();

            
            var entriesToRemove = new List<Entry>();
            foreach (DataGridViewRow row in _entryGrid.SelectedRows)
            {
                int index = row.Index;
                if (index >= 0 && index < _currentEntries.Count)
                {
                    entriesToRemove.Add(_currentEntries[index]);
                }
            }

            // Удаляем из текущего списка и из словаря
            foreach (var entry in entriesToRemove)
            {
                _currentEntries.Remove(entry);
                _data[selectedDept].Remove(entry);
            }

            // Обновляем таблицу
            DepartmentChanged(null, null);

            // Перезаписываем файл
            _writer.Save(_data, _jsonPath);

            MessageBox.Show("Выбранные записи успешно удалены.");
        }

        
        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var snapshot = _reader.GetCurrentSnapshot(_data);
            var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("last_snapshot.json", json);
        }
        
    }
}
