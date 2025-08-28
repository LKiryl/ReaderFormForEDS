using ReaderFormForEDS.Storage;

namespace ReaderFormForEDS
{
    public partial class EntryDetailsForm : Form
    {
        public bool WasEdited { get; private set; }

        private Entry _entry;
        private Label _selectedLabel;

        public EntryDetailsForm(Entry entry)
        {
            _entry = entry;
            InitializeUI();
        }

        private void InitializeUI()
        {
            byte[] iconBytes = Properties.Resources.PersonIcon;
            using (MemoryStream ms = new MemoryStream(iconBytes))
            {
                Icon = new Icon(ms);
            }
            Text = "Информация о записи";
            Size = new Size(600, 600);
            StartPosition = FormStartPosition.CenterParent;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10)
            };

            AddRow(panel, "Фамилия", _entry.SecondName);
            AddRow(panel, "Имя", _entry.Name);
            AddRow(panel, "Отчество", _entry.Patronymic);
            AddRow(panel, "Должность", _entry.Position);
            AddRow(panel, "Идентификационный(личный) номер паспорта", _entry.Identification);
            AddRow(panel, "Телефон", _entry.PhoneNumber);
            AddRow(panel, "Серия и номер паспорта", _entry.SeriesNumber);
            AddRow(panel, "Кем выдан", _entry.WhoIssued);
            AddRow(panel, "Дата выдачи", _entry.WhenIssued);
            AddCheckboxRow(panel, "Наличие ЭЦП с истекшим сертификатом", _entry.IsEDShave);

            Controls.Add(panel);

            var editButton = new Button
            {
                Text = "Редактировать",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(10)
            };
            editButton.Click += EditButton_Click;
            panel.Controls.Add(editButton);
        }
 
        private void AddRow(FlowLayoutPanel parent, string labelText, string valueText)
        {
            var row = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0, 2, 0, 2),
                BackColor = Color.LightSeaGreen
            };

            var label = new Label
            {
                Text = labelText + ":",
                Location = new Point(0, 0),
                Size = new Size(260, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
            };

            var value = new Label
            {
                Text = valueText,
                AutoSize = true, 
                MaximumSize = new Size(260, 0),
                Location = new Point(270, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                AutoEllipsis = true

            };

            var contextMenu = new ContextMenuStrip();
            var copyItem = new ToolStripMenuItem("Копировать");
            copyItem.Click += (s, e) =>
            {
                Clipboard.SetText(value.Text);
                value.BackColor = Color.LightYellow;
                var timer = new System.Windows.Forms.Timer { Interval = 300 };
                timer.Tick += (s2, e2) =>
                {
                    value.BackColor = value.Parent.BackColor;
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            };
            contextMenu.Items.Add(copyItem);
            value.ContextMenuStrip = contextMenu;

            value.Click += (s, e) =>
            {
                _selectedLabel = value; // сохраняем выбранную метку
                value.BackColor = Color.LightYellow;
            };

            row.BackColor = Color.LightGray;
            label.BackColor = Color.LightBlue;
            value.BackColor = Color.LightGreen;
            label.BorderStyle = BorderStyle.FixedSingle;
            value.BorderStyle = BorderStyle.FixedSingle;
            row.Controls.Add(label);
            row.Controls.Add(value);
            parent.Controls.Add(row);
        }

        private void AddCheckboxRow(FlowLayoutPanel parent, string labelText, bool isChecked)
        {
            var row = new Panel
            {
                Size = new Size(540, 30),
                Margin = new Padding(0, 2, 0, 2),
            };

            var label = new Label
            {
                Text = labelText + ":",
                Size = new Size(260, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
            };

            var checkbox = new CheckBox
            {
                Location = new Point(270, 0),
                Checked = isChecked,
                Enabled = false,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.LightGreen,
                ForeColor = Color.Black


            };

            label.BackColor = Color.LightBlue;
            label.BorderStyle = BorderStyle.FixedSingle;
            row.Controls.Add(label);
            row.Controls.Add(checkbox);
            parent.Controls.Add(row);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (_selectedLabel == null)
            {
                MessageBox.Show("Выберите строку для редактирования.");
                return;
            }

            var input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новое значение:", "Редактирование", _selectedLabel.Text);

            if (!string.IsNullOrWhiteSpace(input))
            {
                _selectedLabel.Text = input;
                _selectedLabel.BackColor = Color.LightGreen;

                // Устанавливаем результат диалога
                ApplyChangesToEntry();
                WasEdited = true;

            }
        }

        private void ApplyChangesToEntry()
        {
            foreach (Control control in Controls)
            {
                if (control is FlowLayoutPanel panel)
                {
                    foreach (Control row in panel.Controls)
                    {
                        if (row is Panel p && p.Controls.Count == 2 &&
                            p.Controls[0] is Label label &&
                            p.Controls[1] is Label value)
                        {
                            string field = label.Text.Replace(":", "").Trim();
                            string newValue = value.Text;

                            switch (field)
                            {
                                case "Фамилия": _entry.SecondName = newValue; break;
                                case "Имя": _entry.Name = newValue; break;
                                case "Отчество": _entry.Patronymic = newValue; break;
                                case "Должность": _entry.Position = newValue; break;
                                case "Идентификационный(личный) номер паспорта": _entry.Identification = newValue; break;
                                case "Телефон": _entry.PhoneNumber = newValue; break;
                                case "Серия и номер паспорта": _entry.SeriesNumber = newValue; break;
                                case "Кем выдан": _entry.WhoIssued = newValue; break;
                                case "Дата выдачи": _entry.WhenIssued = newValue; break;
                                    
                            }
                        }
                    }
                }
            }
        }


    }
}

