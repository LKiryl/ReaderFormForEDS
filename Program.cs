namespace ReaderFormForEDS
{
    internal static partial class Program
    {
        
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            try
            {
                var authorizationForm = new AuthorizationForm();
                var result = authorizationForm.ShowDialog();

                if(result == DialogResult.OK)
                {
                    Application.Run(new MainMenuForm());
                }
                else
                {
                    Environment.Exit(0);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка при запуске");
            }
        }
    }
}