using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class RegisterForm : Form
    {
        private Panel mainPanel;
        private TextBox txtUsername, txtEmail, txtPassword, txtFullName, txtAddress, txtPhone;
        private Button btnRegister, btnCancel;
        private Label lblTitle;
        
        public RegisterForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Customer Registration";
            
            mainPanel = new Panel { Size = new Size(350, 450), Location = new Point(25, 25), BackColor = Color.White };
            
            lblTitle = new Label
            {
                Text = "Create Customer Account",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var controls = new[]
            {
                (txtUsername = CreateTextBox(), "Username", 70),
                (txtEmail = CreateTextBox(), "Email", 120),
                (txtPassword = CreateTextBox(), "Password", 170),
                (txtFullName = CreateTextBox(), "Full Name", 220),
                (txtAddress = CreateTextBox(), "Address", 270),
                (txtPhone = CreateTextBox(), "Phone", 320)
            };
            
            txtPassword.UseSystemPasswordChar = true;
            
            foreach (var (textBox, labelText, y) in controls)
            {
                var label = new Label
                {
                    Text = labelText,
                    Size = new Size(100, 20),
                    Location = new Point(25, y - 25),
                    Font = new Font("Segoe UI", 9)
                };
                textBox.Location = new Point(25, y);
                mainPanel.Controls.Add(label);
                mainPanel.Controls.Add(textBox);
            }
            
            btnRegister = new Button
            {
                Text = "REGISTER",
                Size = new Size(120, 35),
                Location = new Point(25, 380),
                BackColor = Color.FromArgb(46, 204, 113),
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
                Location = new Point(180, 380),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(btnRegister);
            mainPanel.Controls.Add(btnCancel);
            this.Controls.Add(mainPanel);
        }
        
        private TextBox CreateTextBox()
        {
            return new TextBox
            {
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
        }
        
        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || 
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please fill all required fields (marked with *).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (txtUsername.Text.Length < 3)
                {
                    MessageBox.Show("Username must be at least 3 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }
                
                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
                
                if (txtPassword.Text.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }
                
                if (AuthService.RegisterCustomer(txtUsername.Text, txtEmail.Text, txtPassword.Text, 
                    txtFullName.Text, txtAddress.Text, txtPhone.Text))
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Registration failed. Username may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}