using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class AdminForm : Form
    {
        private TabControl tabControl;
        private DataGridView dgvProducts, dgvCustomers, dgvOrders;
        private Panel dashboardPanel;
        private Label lblTotalSales, lblActiveOrders, lblLowStock;
        
        public AdminForm()
        {
            InitializeComponent();
            LoadData();
            CheckLowStock();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Admin Panel - Green Life Store";
            
            tabControl = new TabControl
            {
                Size = new Size(980, 650),
                Location = new Point(10, 10)
            };
            
            // Dashboard Tab
            var dashboardTab = new TabPage("Dashboard");
            CreateDashboard(dashboardTab);
            
            // Products Tab
            var productsTab = new TabPage("Manage Products");
            CreateProductsTab(productsTab);
            
            // Customers Tab
            var customersTab = new TabPage("Manage Customers");
            CreateCustomersTab(customersTab);
            
            // Orders Tab
            var ordersTab = new TabPage("Order Management");
            CreateOrdersTab(ordersTab);
            
            tabControl.TabPages.AddRange(new TabPage[] { dashboardTab, productsTab, customersTab, ordersTab });
            this.Controls.Add(tabControl);
        }
        
        private void CreateDashboard(TabPage tab)
        {
            dashboardPanel = new Panel { Size = new Size(950, 600), Location = new Point(10, 10), BackColor = Color.White };
            
            var titleLabel = new Label
            {
                Text = "Admin Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Size = new Size(300, 40),
                Location = new Point(20, 20)
            };
            
            lblTotalSales = new Label
            {
                Text = "Total Sales: $0.00",
                Font = new Font("Segoe UI", 14),
                Size = new Size(200, 30),
                Location = new Point(20, 80),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblActiveOrders = new Label
            {
                Text = "Active Orders: 0",
                Font = new Font("Segoe UI", 14),
                Size = new Size(200, 30),
                Location = new Point(240, 80),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblLowStock = new Label
            {
                Text = "Low Stock Items: 0",
                Font = new Font("Segoe UI", 14),
                Size = new Size(200, 30),
                Location = new Point(460, 80),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            dashboardPanel.Controls.AddRange(new Control[] { titleLabel, lblTotalSales, lblActiveOrders, lblLowStock });
            tab.Controls.Add(dashboardPanel);
        }
        
        private void CreateProductsTab(TabPage tab)
        {
            var btnAdd = new Button
            {
                Text = "Add Product",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.Click += (s, e) => ShowProductForm();
            
            var btnEdit = new Button
            {
                Text = "Edit Product",
                Size = new Size(100, 30),
                Location = new Point(120, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEdit.Click += (s, e) => EditProduct();
            
            var btnDelete = new Button
            {
                Text = "Delete Product",
                Size = new Size(100, 30),
                Location = new Point(230, 10),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += (s, e) => DeleteProduct();
            
            dgvProducts = new DataGridView
            {
                Size = new Size(950, 550),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            tab.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, dgvProducts });
        }
        
        private void CreateCustomersTab(TabPage tab)
        {
            dgvCustomers = new DataGridView
            {
                Size = new Size(950, 580),
                Location = new Point(10, 10),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            tab.Controls.Add(dgvCustomers);
        }
        
        private void CreateOrdersTab(TabPage tab)
        {
            var cmbStatus = new ComboBox
            {
                Size = new Size(120, 25),
                Location = new Point(10, 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new[] { "Pending", "Shipped", "Delivered" });
            
            var btnUpdateStatus = new Button
            {
                Text = "Update Status",
                Size = new Size(100, 25),
                Location = new Point(140, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUpdateStatus.Click += (s, e) => UpdateOrderStatus(cmbStatus.Text);
            
            dgvOrders = new DataGridView
            {
                Size = new Size(950, 550),
                Location = new Point(10, 45),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            tab.Controls.AddRange(new Control[] { cmbStatus, btnUpdateStatus, dgvOrders });
        }
        
        private void LoadData()
        {
            LoadProducts();
            LoadCustomers();
            LoadOrders();
            UpdateDashboard();
        }
        
        private void LoadProducts()
        {
            dgvProducts.DataSource = StoreEngine.Products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Category,
                Price = p.Price.ToString("C"),
                p.Stock,
                p.Supplier
            }).ToList();
        }
        
        private void LoadCustomers()
        {
            dgvCustomers.DataSource = StoreEngine.Customers.Select(c => new
            {
                c.Username,
                c.Email,
                c.FullName,
                c.Address,
                c.Phone
            }).ToList();
        }
        
        private void LoadOrders()
        {
            dgvOrders.DataSource = StoreEngine.Orders.Select(o => new
            {
                o.Id,
                o.CustomerUsername,
                OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                o.Status,
                TotalAmount = o.TotalAmount.ToString("C")
            }).ToList();
        }
        
        private void UpdateDashboard()
        {
            var totalSales = StoreEngine.Orders.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount);
            var activeOrders = StoreEngine.Orders.Count(o => o.Status != "Delivered");
            var lowStockCount = StoreEngine.GetLowStockProducts().Count;
            
            lblTotalSales.Text = $"Total Sales: {totalSales:C}";
            lblActiveOrders.Text = $"Active Orders: {activeOrders}";
            lblLowStock.Text = $"Low Stock Items: {lowStockCount}";
        }
        
        private void ShowProductForm(Product product = null)
        {
            using (var form = new ProductForm(product))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    UpdateDashboard();
                }
            }
        }
        
        private void EditProduct()
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                var product = StoreEngine.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                    ShowProductForm(product);
            }
        }
        
        private void DeleteProduct()
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    StoreEngine.DeleteProduct(id);
                    LoadProducts();
                    UpdateDashboard();
                }
            }
        }
        
        private void UpdateOrderStatus(string status)
        {
            if (dgvOrders.SelectedRows.Count > 0 && !string.IsNullOrEmpty(status))
            {
                var id = (int)dgvOrders.SelectedRows[0].Cells["Id"].Value;
                StoreEngine.UpdateOrderStatus(id, status);
                LoadOrders();
                UpdateDashboard();
            }
        }
        
        private void CheckLowStock()
        {
            var lowStockProducts = StoreEngine.GetLowStockProducts();
            if (lowStockProducts.Any())
            {
                var message = $"Low Stock Alert!\n\nThe following products are running low:\n\n";
                foreach (var product in lowStockProducts)
                {
                    message += $"• {product.Name}: {product.Stock} remaining\n";
                }
                MessageBox.Show(message, "Low Stock Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
