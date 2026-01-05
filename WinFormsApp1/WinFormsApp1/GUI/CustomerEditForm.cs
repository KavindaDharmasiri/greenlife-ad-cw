using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class CustomerEditForm : Form
    {
        private Customer customer;
        private TextBox txtUsername, txtEmail, txtFullName, txtAddress, txtPhone;
        private Button btnSave, btnCancel;
        
        public CustomerEditForm(Customer selectedCustomer)
        {
            customer = selectedCustomer;
            InitializeComponent();
            LoadCustomerData();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Edit Customer Information";
            
            var lblTitle = new Label
            {
                Text = "Edit Customer Details",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(350, 30),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            // Username (read-only)
            var lblUsername = new Label { Text = "Username:", Size = new Size(100, 20), Location = new Point(50, 70) };
            txtUsername = new TextBox { Size = new Size(250, 25), Location = new Point(50, 95), ReadOnly = true, BackColor = Color.LightGray };
            
            // Email
            var lblEmail = new Label { Text = "Email:", Size = new Size(100, 20), Location = new Point(50, 130) };
            txtEmail = new TextBox { Size = new Size(250, 25), Location = new Point(50, 155) };
            
            // Full Name
            var lblFullName = new Label { Text = "Full Name:", Size = new Size(100, 20), Location = new Point(50, 190) };
            txtFullName = new TextBox { Size = new Size(250, 25), Location = new Point(50, 215) };
            
            // Address
            var lblAddress = new Label { Text = "Address:", Size = new Size(100, 20), Location = new Point(50, 250) };
            txtAddress = new TextBox { Size = new Size(250, 25), Location = new Point(50, 275) };
            
            // Phone
            var lblPhone = new Label { Text = "Phone:", Size = new Size(100, 20), Location = new Point(50, 310) };
            txtPhone = new TextBox { Size = new Size(250, 25), Location = new Point(50, 335) };
            
            // Buttons
            btnSave = new Button
            {
                Text = "SAVE CHANGES",
                Size = new Size(120, 35),
                Location = new Point(50, 380),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            
            btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(100, 35),
                Location = new Point(200, 380),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblUsername, txtUsername, lblEmail, txtEmail,
                lblFullName, txtFullName, lblAddress, txtAddress,
                lblPhone, txtPhone, btnSave, btnCancel
            });
        }
        
        private void LoadCustomerData()
        {
            txtUsername.Text = customer.Username;
            txtEmail.Text = customer.Email;
            txtFullName.Text = customer.FullName;
            txtAddress.Text = customer.Address;
            txtPhone.Text = customer.Phone;
        }
        
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Email is required.", "Validation Error");
                    return;
                }
                
                if (!txtEmail.Text.Contains("@"))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error");
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Full name is required.", "Validation Error");
                    return;
                }
                
                // Update customer
                customer.Email = txtEmail.Text.Trim();
                customer.FullName = txtFullName.Text.Trim();
                customer.Address = txtAddress.Text.Trim();
                customer.Phone = txtPhone.Text.Trim();
                
                // Save to database
                if (DatabaseService.UpdateCustomer(customer))
                {
                    MessageBox.Show("Customer information updated successfully!", "Success");
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Failed to update customer information.", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating customer: {ex.Message}", "Error");
            }
        }
    }
}