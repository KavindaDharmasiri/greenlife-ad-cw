using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class LoginForm : Form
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
        private PictureBox iconBox;
        
        public User AuthenticatedUser { get; private set; }
        
        public LoginForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.mainPanel = new Panel();
            this.headerPanel = new Panel();
            this.loginPanel = new Panel();
            this.titleLabel = new Label();
            this.subtitleLabel = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnRegister = new Button();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.iconBox = new PictureBox();
            
            this.SuspendLayout();
            
            // Form
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Green Life Store - Login";
            this.BackColor = Color.FromArgb(240, 240, 240);
            
            // Main Panel
            this.mainPanel.Size = new Size(400, 550);
            this.mainPanel.Location = new Point(25, 25);
            this.mainPanel.BackColor = Color.White;
            
            // Header Panel
            this.headerPanel.Size = new Size(400, 120);
            this.headerPanel.Location = new Point(0, 0);
            this.headerPanel.BackColor = Color.FromArgb(41, 128, 185);
            
            // Icon
            this.iconBox.Size = new Size(60, 60);
            this.iconBox.Location = new Point(170, 20);
            this.iconBox.BackColor = Color.White;
            this.iconBox.BorderStyle = BorderStyle.FixedSingle;
            
            // Title
            this.titleLabel.Text = "GREEN LIFE STORE";
            this.titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Size = new Size(300, 30);
            this.titleLabel.Location = new Point(50, 85);
            this.titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            
            // Login Panel
            this.loginPanel.Size = new Size(320, 350);
            this.loginPanel.Location = new Point(40, 150);
            this.loginPanel.BackColor = Color.White;
            
            // Subtitle
            this.subtitleLabel.Text = "Please enter your credentials";
            this.subtitleLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.subtitleLabel.ForeColor = Color.FromArgb(100, 100, 100);
            this.subtitleLabel.Size = new Size(300, 25);
            this.subtitleLabel.Location = new Point(10, 20);
            this.subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            
            // Username Label
            this.lblUsername.Text = "Username";
            this.lblUsername.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.lblUsername.ForeColor = Color.FromArgb(70, 70, 70);
            this.lblUsername.Size = new Size(100, 20);
            this.lblUsername.Location = new Point(20, 70);
            
            // Username TextBox
            this.txtUsername.Size = new Size(280, 35);
            this.txtUsername.Location = new Point(20, 95);
            this.txtUsername.Font = new Font("Segoe UI", 11);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            this.txtUsername.BackColor = Color.FromArgb(250, 250, 250);
            
            // Password Label
            this.lblPassword.Text = "Password";
            this.lblPassword.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.lblPassword.ForeColor = Color.FromArgb(70, 70, 70);
            this.lblPassword.Size = new Size(100, 20);
            this.lblPassword.Location = new Point(20, 140);
            
            // Password TextBox
            this.txtPassword.Size = new Size(280, 35);
            this.txtPassword.Location = new Point(20, 165);
            this.txtPassword.Font = new Font("Segoe UI", 11);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.BackColor = Color.FromArgb(250, 250, 250);
            
            // Login Button
            this.btnLogin.Size = new Size(280, 45);
            this.btnLogin.Location = new Point(20, 220);
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            
            // Register Button
            this.btnRegister.Size = new Size(280, 45);
            this.btnRegister.Location = new Point(20, 280);
            this.btnRegister.Text = "REGISTER AS CUSTOMER";
            this.btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.btnRegister.BackColor = Color.FromArgb(46, 204, 113);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            
            // Admin Register Link
            var lblAdminRegister = new Label
            {
                Text = "Need admin access? Contact system administrator",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(280, 20),
                Location = new Point(20, 335),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblAdminRegister.Click += (s, e) => {
                using (var adminRegForm = new AdminRegisterForm())
                {
                    adminRegForm.ShowDialog();
                }
            };
            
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
            
            this.mainPanel.Paint += MainPanel_Paint;
            
            this.ResumeLayout(false);
        }
        
        private void MainPanel_Paint(object? sender, PaintEventArgs e)
        {
            using (var brush = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(brush, 3, 3, mainPanel.Width, mainPanel.Height);
            }
        }
        
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                AuthenticatedUser = AuthService.AuthenticateUser(txtUsername.Text, txtPassword.Text);
                if (AuthenticatedUser != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid credentials!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                if (registerForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Registration successful! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}