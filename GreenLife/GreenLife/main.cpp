#include "DatabaseConnection.h"
#using <System.Windows.Forms.dll>

using namespace System;
using namespace System::Windows::Forms;

int main()
{
    Application::EnableVisualStyles();
    Application::SetCompatibleTextRenderingDefault(false);
    
    // Initialize database connection
    if (DatabaseConnection::Connect())
    {
        MessageBox::Show("Database connected successfully!", "GreenLife", MessageBoxButtons::OK, MessageBoxIcon::Information);
    }
    else
    {
        MessageBox::Show("Failed to connect to database!", "GreenLife", MessageBoxButtons::OK, MessageBoxIcon::Error);
    }
    
    // Application::Run(gcnew MainForm()); // Uncomment when MainForm is created
    
    DatabaseConnection::Disconnect();
    return 0;
}