using WinFormsApp1.GUI;
using WinFormsApp1.Backend;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Initialize database
            if (!DatabaseService.InitializeDatabase())
            {
                MessageBox.Show("Failed to connect to database. Please ensure MySQL is running.", "Database Error");
                return;
            }
            
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    var user = loginForm.AuthenticatedUser;
                    
                    if (user is Admin)
                    {
                        Application.Run(new AdminForm());
                    }
                    else if (user is Customer customer)
                    {
                        Application.Run(new CustomerForm(customer));
                    }
                }
            }
        }
    }
}