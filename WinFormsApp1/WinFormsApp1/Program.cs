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
            
            // Initialize database using Entity Framework
            try
            {
                using var context = new StoreDbContext();
                context.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed. Running in offline mode.\n\nError: {ex.Message}", "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            bool keepRunning = true;
            while (keepRunning)
            {
                using (ModernLoginForm loginForm = new ModernLoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        var user = loginForm.AuthenticatedUser;
                        
                        if (user is Admin)
                        {
                            using (var adminForm = new AdminForm())
                            {
                                if (adminForm.ShowDialog() != DialogResult.Cancel)
                                    keepRunning = false;
                            }
                        }
                        else if (user is Customer customer)
                        {
                            using (var customerForm = new CustomerForm(customer))
                            {
                                if (customerForm.ShowDialog() != DialogResult.Cancel)
                                    keepRunning = false;
                            }
                        }
                    }
                    else
                    {
                        keepRunning = false;
                    }
                }
            }
        }
    }
}