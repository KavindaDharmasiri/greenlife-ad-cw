using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class ProductForm : Form
    {
        private Product currentProduct;
        private TextBox txtName, txtCategory, txtPrice, txtStock, txtSupplier;
        private Button btnSave, btnCancel;
        
        public ProductForm(Product product = null)
        {
            currentProduct = product;
            InitializeComponent();
            if (product != null)
                LoadProductData();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = currentProduct == null ? "Add Product" : "Edit Product";
            
            var lblTitle = new Label
            {
                Text = currentProduct == null ? "Add New Product" : "Edit Product",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 30),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            // Name
            var lblName = new Label { Text = "Product Name *", Size = new Size(100, 20), Location = new Point(50, 70) };
            txtName = new TextBox { Size = new Size(250, 25), Location = new Point(50, 95) };
            
            // Category
            var lblCategory = new Label { Text = "Category *", Size = new Size(100, 20), Location = new Point(50, 130) };
            txtCategory = new TextBox { Size = new Size(250, 25), Location = new Point(50, 155) };
            
            // Price
            var lblPrice = new Label { Text = "Price *", Size = new Size(100, 20), Location = new Point(50, 190) };
            txtPrice = new TextBox { Size = new Size(250, 25), Location = new Point(50, 215) };
            
            // Stock
            var lblStock = new Label { Text = "Stock Quantity *", Size = new Size(100, 20), Location = new Point(50, 250) };
            txtStock = new TextBox { Size = new Size(250, 25), Location = new Point(50, 275) };
            
            // Supplier
            var lblSupplier = new Label { Text = "Supplier", Size = new Size(100, 20), Location = new Point(50, 310) };
            txtSupplier = new TextBox { Size = new Size(250, 25), Location = new Point(50, 335) };
            
            // Buttons
            btnSave = new Button
            {
                Text = "SAVE",
                Size = new Size(100, 35),
                Location = new Point(50, 380),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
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
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblName, txtName, lblCategory, txtCategory,
                lblPrice, txtPrice, lblStock, txtStock, lblSupplier, txtSupplier,
                btnSave, btnCancel
            });
        }
        
        private void LoadProductData()
        {
            txtName.Text = currentProduct.Name;
            txtCategory.Text = currentProduct.Category;
            txtPrice.Text = currentProduct.Price.ToString();
            txtStock.Text = currentProduct.Stock.ToString();
            txtSupplier.Text = currentProduct.Supplier;
        }
        
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Product name is required.", "Validation Error");
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(txtCategory.Text))
                {
                    MessageBox.Show("Category is required.", "Validation Error");
                    return;
                }
                
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error");
                    return;
                }
                
                if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Please enter a valid stock quantity.", "Validation Error");
                    return;
                }
                
                if (currentProduct == null)
                {
                    // Add new product
                    var product = new Product
                    {
                        Name = txtName.Text.Trim(),
                        Category = txtCategory.Text.Trim(),
                        Price = price,
                        Stock = stock,
                        Supplier = txtSupplier.Text.Trim()
                    };
                    
                    StoreEngine.AddProduct(product);
                }
                else
                {
                    // Update existing product
                    currentProduct.Name = txtName.Text.Trim();
                    currentProduct.Category = txtCategory.Text.Trim();
                    currentProduct.Price = price;
                    currentProduct.Stock = stock;
                    currentProduct.Supplier = txtSupplier.Text.Trim();
                    
                    StoreEngine.UpdateProduct(currentProduct);
                }
                
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Error");
            }
        }
    }
}