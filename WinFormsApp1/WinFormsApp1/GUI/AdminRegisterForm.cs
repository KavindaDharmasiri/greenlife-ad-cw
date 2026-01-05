using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class AdminRegisterForm : Form
    {
        private TextBox txtUsername, txtEmail, txtPassword;
        private Button btnRegister, btnCancel;
        
        public AdminRegisterForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Admin Registration";
            this.BackColor = Color.White;
            
            var lblTitle = new Label
            {
                Text = "Create Admin Account",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            // Username
            var lblUsername = new Label 
            { 
                Text = "Username *", 
                Size = new Size(100, 20), 
                Location = new Point(50, 70),
                Font = new Font("Segoe UI", 9)
            };
            txtUsername = new TextBox 
            { 
                Size = new Size(250, 25), 
                Location = new Point(50, 95),
                Font = new Font("Segoe UI", 10)
            };
            
            // Email
            var lblEmail = new Label 
            { 
                Text = "Email *", 
                Size = new Size(100, 20), 
                Location = new Point(50, 130),
                Font = new Font("Segoe UI", 9)
            };
            txtEmail = new TextBox 
            { 
                Size = new Size(250, 25), 
                Location = new Point(50, 155),
                Font = new Font("Segoe UI", 10)
            };
            
            // Password
            var lblPassword = new Label 
            { 
                Text = "Password *", 
                Size = new Size(100, 20), 
                Location = new Point(50, 190),
                Font = new Font("Segoe UI", 9)
            };
            txtPassword = new TextBox 
            { 
                Size = new Size(250, 25), 
                Location = new Point(50, 215), 
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10)
            };
            
            // Buttons
            btnRegister = new Button
            {
                Text = "CREATE ADMIN",
                Size = new Size(120, 35),
                Location = new Point(50, 270),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            
            btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(120, 35),
                Location = new Point(180, 270),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            this.Controls.AddRange(new Control[] { 
                lblTitle, lblUsername, txtUsername, lblEmail, txtEmail, 
                lblPassword, txtPassword, btnRegister, btnCancel 
            });
        }
        
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }
                
                if (txtUsername.Text.Length < 3)
                {
                    MessageBox.Show("Username must be at least 3 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
                
                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }
                
                if (txtPassword.Text.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }
                
                // Check if username already exists
                var existingUsers = DatabaseService.GetAllCustomers();
                if (existingUsers.Any(u => u.Username.ToLower() == txtUsername.Text.ToLower()))
                {
                    MessageBox.Show("Username already exists. Please choose a different username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }
                
                // Create admin
                var admin = new Admin
                {
                    Username = txtUsername.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Password = AuthService.HashPassword(txtPassword.Text),
                    AdminLevel = "Administrator"
                };
                
                if (DatabaseService.SaveUser(admin))
                {
                    MessageBox.Show("Admin account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Failed to create admin account. Username may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating admin account: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}