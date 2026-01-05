using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class ModernLoginForm : Form
    {
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel loginPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblUsername;
        private Label lblPassword;
        private Label iconBox;
        
        public User AuthenticatedUser { get; private set; }
        
        public ModernLoginForm()
        {
            InitializeComponent();
            UIHelper.FadeIn(this);
        }
        
        private void InitializeComponent()
        {
            // Form
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Text = "Green Life Store - Login";
            this.BackColor = UIHelper.LightGray;
            
            // Main Panel with shadow
            this.mainPanel = UIHelper.CreateCardPanel(new Point(25, 25), new Size(450, 600), UIHelper.White);
            
            // Header Panel with gradient
            this.headerPanel = new Panel
            {
                Size = new Size(450, 140),
                Location = new Point(0, 0),
                BackColor = UIHelper.PrimaryGreen
            };
            
            // Icon with modern symbol
            this.iconBox = new Label
            {
                Text = UIHelper.Icons.User,
                Font = new Font("Segoe UI Emoji", 32),
                Size = new Size(80, 60),
                Location = new Point(185, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = Color.White
            };
            
            // Title with modern font
            this.titleLabel = new Label
            {
                Text = "GREEN LIFE STORE",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(400, 35),
                Location = new Point(25, 90),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            
            // Login Panel
            this.loginPanel = new Panel
            {
                Size = new Size(380, 400),
                Location = new Point(35, 160),
                BackColor = Color.Transparent
            };
            
            // Subtitle
            this.subtitleLabel = UIHelper.CreateModernLabel(
                "Welcome back! Please sign in to your account",
                new Point(20, 20),
                new Font("Segoe UI", 11),
                Color.FromArgb(100, 100, 100)
            );
            this.subtitleLabel.Size = new Size(340, 25);
            this.subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            
            // Username section
            this.lblUsername = UIHelper.CreateModernLabel(
                $"{UIHelper.Icons.User} Username",
                new Point(20, 70),
                new Font("Segoe UI", 10, FontStyle.Bold)
            );
            
            this.txtUsername = UIHelper.CreateModernTextBox(
                new Point(20, 95),
                new Size(340, 35),
                "Enter your username"
            );
            
            // Password section
            this.lblPassword = UIHelper.CreateModernLabel(
                "🔒 Password",
                new Point(20, 150),
                new Font("Segoe UI", 10, FontStyle.Bold)
            );
            
            this.txtPassword = UIHelper.CreateModernTextBox(
                new Point(20, 175),
                new Size(340, 35)
            );
            this.txtPassword.UseSystemPasswordChar = true;
            
            // Login Button with icon
            this.btnLogin = UIHelper.CreateModernButton(
                "🚀 LOGIN",
                UIHelper.PrimaryBlue,
                new Point(20, 240),
                new Size(340, 45)
            );
            this.btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            
            // Register Button with icon
            this.btnRegister = UIHelper.CreateModernButton(
                $"{UIHelper.Icons.Add} REGISTER AS CUSTOMER",
                UIHelper.PrimaryGreen,
                new Point(20, 300),
                new Size(340, 45)
            );
            this.btnRegister.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            
            // Admin Register Link with icon
            var lblAdminRegister = UIHelper.CreateModernLabel(
                $"{UIHelper.Icons.Settings} Need admin access? Contact system administrator",
                new Point(20, 360),
                new Font("Segoe UI", 9, FontStyle.Italic),
                Color.FromArgb(120, 120, 120)
            );
            lblAdminRegister.Size = new Size(340, 20);
            lblAdminRegister.TextAlign = ContentAlignment.MiddleCenter;
            lblAdminRegister.Cursor = Cursors.Hand;
            lblAdminRegister.Click += (s, e) => {
                using (var adminRegForm = new AdminRegisterForm())
                {
                    adminRegForm.ShowDialog();
                }
            };
            
            // Add hover effect to admin link
            lblAdminRegister.MouseEnter += (s, e) => lblAdminRegister.ForeColor = UIHelper.PrimaryBlue;
            lblAdminRegister.MouseLeave += (s, e) => lblAdminRegister.ForeColor = Color.FromArgb(120, 120, 120);
            
            // Add controls to panels
            this.headerPanel.Controls.Add(this.iconBox);
            this.headerPanel.Controls.Add(this.titleLabel);
            
            this.loginPanel.Controls.Add(this.subtitleLabel);
            this.loginPanel.Controls.Add(this.lblUsername);
            this.loginPanel.Controls.Add(this.txtUsername);
            this.loginPanel.Controls.Add(this.lblPassword);
            this.loginPanel.Controls.Add(this.txtPassword);
            this.loginPanel.Controls.Add(this.btnLogin);
            this.loginPanel.Controls.Add(this.btnRegister);
            this.loginPanel.Controls.Add(lblAdminRegister);
            
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.loginPanel);
            
            this.Controls.Add(this.mainPanel);
        }
        
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                // Get actual text, not placeholder
                var username = txtUsername.ForeColor == Color.Gray ? "" : txtUsername.Text;
                var password = txtPassword.Text;
                
                AuthenticatedUser = AuthService.AuthenticateUser(username, password);
                if (AuthenticatedUser != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("❌ Invalid credentials! Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                if (registerForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("✅ Registration successful! Please login with your new account.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}