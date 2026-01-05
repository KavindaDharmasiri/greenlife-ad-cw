using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class DiscountForm : Form
    {
        private Product selectedProduct;
        private TextBox txtDiscount;
        private Button btnApply, btnCancel;
        private Label lblProductInfo;
        
        public DiscountForm(Product product = null)
        {
            selectedProduct = product;
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Apply Product Discount";
            
            var lblTitle = new Label
            {
                Text = "Apply Discount",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblProductInfo = new Label
            {
                Text = selectedProduct != null ? $"Product: {selectedProduct.Name}\nCurrent Price: {selectedProduct.Price:C}" : "No product selected",
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 40),
                Location = new Point(50, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var lblDiscount = new Label { Text = "Discount %:", Size = new Size(100, 20), Location = new Point(50, 130) };
            txtDiscount = new TextBox { Size = new Size(100, 25), Location = new Point(50, 155) };
            
            btnApply = new Button
            {
                Text = "APPLY",
                Size = new Size(100, 35),
                Location = new Point(50, 210),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.Click += BtnApply_Click;
            
            btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(100, 35),
                Location = new Point(200, 210),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblProductInfo, lblDiscount, txtDiscount, btnApply, btnCancel
            });
        }
        
        private void BtnApply_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProduct == null)
                {
                    MessageBox.Show("No product selected.", "Error");
                    return;
                }
                
                if (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Please enter a valid discount percentage (0-100).", "Validation Error");
                    return;
                }
                
                selectedProduct.DiscountPercentage = discount;
                
                if (StoreEngine.UpdateProduct(selectedProduct))
                {
                    MessageBox.Show($"Discount applied!\nProduct: {selectedProduct.Name}\nOriginal: {selectedProduct.Price:C}\nDiscount: {discount}%\nNew Price: {selectedProduct.DiscountedPrice:C}\nYou Save: {(selectedProduct.Price - selectedProduct.DiscountedPrice):C}", "Success");
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Failed to apply discount.", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying discount: {ex.Message}", "Error");
            }
        }
    }
}