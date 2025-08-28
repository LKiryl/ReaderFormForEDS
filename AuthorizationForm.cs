namespace ReaderFormForEDS
{
    public partial class AuthorizationForm: Form
    {
        public AuthorizationForm()
        {

            InitializeComponent();
            byte[] iconBytes = Properties.Resources.AppIcon;
            using (MemoryStream ms = new MemoryStream(iconBytes))
            {
                Icon = new Icon(ms);
            }
            Text = "Введите пароль";
            Size = new Size(300, 150);
            StartPosition = FormStartPosition.CenterScreen;

            var label = new Label
            {
                Text = "Пароль:",
                Location = new Point(20, 20),
                Size = new Size(60, 20)
            };

            var textBox = new TextBox
            {
                Location = new Point(90, 20),
                Size = new Size(150, 20),
                UseSystemPasswordChar = true
            };

            var button = new Button
            {
                Text = "ОК",
                Location = new Point(90, 60),
                Size = new Size(80, 30)
            };

            button.Click += (s, e) =>
            {
                
                if (textBox.Text == "22222")
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Пароль неверный!");
                    textBox.Clear();
                    textBox.Focus();
                }
            };

            Controls.Add(label);
            Controls.Add(textBox);
            Controls.Add(button);
        }


    }
}
