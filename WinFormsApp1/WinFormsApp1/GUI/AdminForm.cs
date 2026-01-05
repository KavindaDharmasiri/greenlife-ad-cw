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
            
            // Add logout button
            var btnLogout = new Button
            {
                Text = "Logout",
                Size = new Size(80, 30),
                Location = new Point(900, 10),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            
            tabControl = new TabControl
            {
                Size = new Size(980, 650),
                Location = new Point(10, 50)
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
            this.Controls.Add(btnLogout);
            this.Controls.Add(tabControl);
        }
        
        private void CreateDashboard(TabPage tab)
        {
            dashboardPanel = new Panel { Size = new Size(950, 600), Location = new Point(10, 10), BackColor = Color.FromArgb(248, 249, 250) };
            
            var titleLabel = new Label
            {
                Text = "📊 Admin Dashboard",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Size = new Size(400, 50),
                Location = new Point(30, 20),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            // Stats Cards Row 1
            var salesCard = CreateStatsCard("💰", "Total Sales", "$0.00", Color.FromArgb(46, 204, 113), new Point(30, 90));
            lblTotalSales = salesCard.Controls.OfType<Label>().Last();
            
            var ordersCard = CreateStatsCard("📦", "Active Orders", "0", Color.FromArgb(52, 152, 219), new Point(270, 90));
            lblActiveOrders = ordersCard.Controls.OfType<Label>().Last();
            
            var stockCard = CreateStatsCard("⚠️", "Low Stock", "0", Color.FromArgb(231, 76, 60), new Point(510, 90));
            lblLowStock = stockCard.Controls.OfType<Label>().Last();
            
            var productsCard = CreateStatsCard("📋", "Total Products", "0", Color.FromArgb(155, 89, 182), new Point(750, 90));
            var lblTotalProducts = productsCard.Controls.OfType<Label>().Last();
            
            // Stats Cards Row 2
            var customersCard = CreateStatsCard("👥", "Customers", "0", Color.FromArgb(230, 126, 34), new Point(30, 220));
            var lblTotalCustomers = customersCard.Controls.OfType<Label>().Last();
            
            var deliveredCard = CreateStatsCard("✅", "Delivered", "0", Color.FromArgb(39, 174, 96), new Point(270, 220));
            var lblDeliveredOrders = deliveredCard.Controls.OfType<Label>().Last();
            
            // Action Buttons
            var btnReports = CreateActionButton("📊 Generate Reports", Color.FromArgb(155, 89, 182), new Point(30, 370));
            btnReports.Click += (s, e) => {
                using (var reportsForm = new ReportsForm())
                {
                    reportsForm.ShowDialog();
                }
            };
            
            var btnApplyDiscount = CreateActionButton("🏷️ Apply Discounts", Color.FromArgb(230, 126, 34), new Point(220, 370));
            btnApplyDiscount.Click += (s, e) => {
                using (var discountForm = new DiscountForm())
                {
                    if (discountForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                    }
                }
            };
            
            var btnManageProducts = CreateActionButton("📦 Manage Products", Color.FromArgb(52, 152, 219), new Point(410, 370));
            btnManageProducts.Click += (s, e) => tabControl.SelectedIndex = 1;
            
            var btnManageOrders = CreateActionButton("📋 Manage Orders", Color.FromArgb(46, 204, 113), new Point(600, 370));
            btnManageOrders.Click += (s, e) => tabControl.SelectedIndex = 3;
            
            dashboardPanel.Controls.AddRange(new Control[] { 
                titleLabel, salesCard, ordersCard, stockCard, productsCard, 
                customersCard, deliveredCard, btnReports, btnApplyDiscount, 
                btnManageProducts, btnManageOrders 
            });
            tab.Controls.Add(dashboardPanel);
        }
        
        private Panel CreateStatsCard(string icon, string title, string value, Color color, Point location)
        {
            var card = new Panel
            {
                Size = new Size(200, 100),
                Location = location,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            
            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 24),
                Size = new Size(50, 40),
                Location = new Point(15, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 20),
                Location = new Point(70, 20),
                ForeColor = Color.FromArgb(127, 140, 141)
            };
            
            var valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(120, 30),
                Location = new Point(70, 40),
                ForeColor = color
            };
            
            var bottomBorder = new Panel
            {
                Size = new Size(200, 4),
                Location = new Point(0, 96),
                BackColor = color
            };
            
            card.Controls.AddRange(new Control[] { iconLabel, titleLabel, valueLabel, bottomBorder });
            return card;
        }
        
        private Button CreateActionButton(string text, Color color, Point location)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(180, 45),
                Location = location,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(color.R - 20, color.G - 20, color.B - 20);
            return button;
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
            
            var btnApplyDiscount = new Button
            {
                Text = "Apply Discount",
                Size = new Size(120, 30),
                Location = new Point(340, 10),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnApplyDiscount.FlatAppearance.BorderSize = 0;
            btnApplyDiscount.Click += (s, e) => ApplyDiscountToSelected();
            
            var btnViewReviews = new Button
            {
                Text = "📝 View Reviews",
                Size = new Size(120, 30),
                Location = new Point(470, 10),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewReviews.FlatAppearance.BorderSize = 0;
            btnViewReviews.Click += (s, e) => ViewProductReviews();
            
            dgvProducts = new DataGridView
            {
                Size = new Size(950, 520),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            tab.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnApplyDiscount, btnViewReviews, dgvProducts });
        }
        
        private void CreateCustomersTab(TabPage tab)
        {
            var btnEdit = new Button
            {
                Text = "Edit Customer",
                Size = new Size(120, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += (s, e) => EditCustomer();
            
            var btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 30),
                Location = new Point(140, 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadCustomers();
            
            dgvCustomers = new DataGridView
            {
                Size = new Size(950, 550),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };
            
            tab.Controls.AddRange(new Control[] { btnEdit, btnRefresh, dgvCustomers });
        }
        
        private void CreateOrdersTab(TabPage tab)
        {
            var lblStatus = new Label
            {
                Text = "Update Status:",
                Size = new Size(100, 20),
                Location = new Point(10, 15)
            };
            
            var cmbStatus = new ComboBox
            {
                Size = new Size(120, 25),
                Location = new Point(120, 12),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new[] { "Pending", "Shipped", "Delivered" });
            
            var btnUpdateStatus = new Button
            {
                Text = "Update Status",
                Size = new Size(120, 25),
                Location = new Point(250, 12),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUpdateStatus.FlatAppearance.BorderSize = 0;
            btnUpdateStatus.Click += (s, e) => UpdateOrderStatus(cmbStatus.Text);
            
            var btnRefreshOrders = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 25),
                Location = new Point(380, 12),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefreshOrders.FlatAppearance.BorderSize = 0;
            btnRefreshOrders.Click += (s, e) => LoadOrders();
            
            var btnViewDetails = new Button
            {
                Text = "View Details",
                Size = new Size(100, 25),
                Location = new Point(490, 12),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.Click += (s, e) => ViewOrderDetails();
            
            var btnExportCSV = new Button
            {
                Text = "📊 Export CSV",
                Size = new Size(100, 25),
                Location = new Point(600, 12),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportCSV.FlatAppearance.BorderSize = 0;
            btnExportCSV.Click += (s, e) => ExportOrdersToCSV();
            
            var btnExportPDF = new Button
            {
                Text = "📄 Export PDF",
                Size = new Size(100, 25),
                Location = new Point(710, 12),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportPDF.FlatAppearance.BorderSize = 0;
            btnExportPDF.Click += (s, e) => ExportOrdersToPDF();
            
            dgvOrders = new DataGridView
            {
                Size = new Size(950, 520),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };
            
            tab.Controls.AddRange(new Control[] { lblStatus, cmbStatus, btnUpdateStatus, btnRefreshOrders, btnViewDetails, btnExportCSV, btnExportPDF, dgvOrders });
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
            try
            {
                var products = StoreEngine.Products;
                System.Diagnostics.Debug.WriteLine($"Admin loading {products.Count} products");
                
                dgvProducts.DataSource = products.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    Price = p.Price.ToString("C"),
                    Discount = p.DiscountPercentage > 0 ? $"{p.DiscountPercentage}%" : "None",
                    p.Stock,
                    p.Supplier
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error");
            }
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
            try
            {
                var orders = StoreEngine.Orders;
                dgvOrders.DataSource = orders.Select(o => new
                {
                    o.Id,
                    o.CustomerUsername,
                    OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                    o.Status,
                    TotalAmount = o.TotalAmount.ToString("C"),
                    ItemCount = o.Items?.Count ?? 0
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error");
            }
        }
        
        private void UpdateDashboard()
        {
            var totalSales = StoreEngine.Orders.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount);
            var activeOrders = StoreEngine.Orders.Count(o => o.Status != "Delivered");
            var lowStockCount = StoreEngine.GetLowStockProducts().Count;
            var totalProducts = StoreEngine.Products.Count;
            var totalCustomers = StoreEngine.Customers.Count;
            var deliveredOrders = StoreEngine.Orders.Count(o => o.Status == "Delivered");
            
            lblTotalSales.Text = totalSales.ToString("C");
            lblActiveOrders.Text = activeOrders.ToString();
            lblLowStock.Text = lowStockCount.ToString();
            
            // Update additional stats
            var lblTotalProducts = dashboardPanel.Controls.OfType<Panel>().Skip(3).First().Controls.OfType<Label>().Last();
            var lblTotalCustomers = dashboardPanel.Controls.OfType<Panel>().Skip(4).First().Controls.OfType<Label>().Last();
            var lblDeliveredOrders = dashboardPanel.Controls.OfType<Panel>().Skip(5).First().Controls.OfType<Label>().Last();
            
            lblTotalProducts.Text = totalProducts.ToString();
            lblTotalCustomers.Text = totalCustomers.ToString();
            lblDeliveredOrders.Text = deliveredOrders.ToString();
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
                try
                {
                    var id = (int)dgvOrders.SelectedRows[0].Cells["Id"].Value;
                    var currentStatus = dgvOrders.SelectedRows[0].Cells["Status"].Value.ToString();
                    
                    if (currentStatus == status)
                    {
                        MessageBox.Show($"Order is already {status}.", "No Change Needed");
                        return;
                    }
                    
                    if (StoreEngine.UpdateOrderStatus(id, status))
                    {
                        MessageBox.Show($"Order #{id} status updated to {status}.", "Success");
                        LoadOrders();
                        UpdateDashboard();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update order status.", "Error");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating order: {ex.Message}", "Error");
                }
            }
            else
            {
                MessageBox.Show("Please select an order and choose a status.", "Selection Required");
            }
        }
        
        private void ViewOrderDetails()
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                try
                {
                    var id = (int)dgvOrders.SelectedRows[0].Cells["Id"].Value;
                    var order = StoreEngine.Orders.FirstOrDefault(o => o.Id == id);
                    if (order != null)
                    {
                        using (var detailsForm = new OrderDetailsForm(order))
                        {
                            detailsForm.ShowDialog();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error viewing order details: {ex.Message}", "Error");
                }
            }
            else
            {
                MessageBox.Show("Please select an order to view details.", "Selection Required");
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
        
        private void EditCustomer()
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                var username = dgvCustomers.SelectedRows[0].Cells["Username"].Value.ToString();
                var customer = StoreEngine.Customers.FirstOrDefault(c => c.Username == username);
                if (customer != null)
                {
                    using (var editForm = new CustomerEditForm(customer))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadCustomers();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to edit.", "Selection Required");
            }
        }
        
        private void ApplyDiscountToSelected()
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                var product = StoreEngine.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    using (var discountForm = new DiscountForm(product))
                    {
                        if (discountForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts();
                            UpdateDashboard();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to apply discount.", "Selection Required");
            }
        }
        
        private void ViewProductReviews()
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                var product = StoreEngine.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    using (var reviewForm = new ReviewForm(product))
                    {
                        reviewForm.ShowDialog();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to view reviews.", "Selection Required");
            }
        }
        
        private void ExportOrdersToCSV()
        {
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveDialog.FileName = $"Orders_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var csv = new System.Text.StringBuilder();
                        csv.AppendLine("Order ID,Customer,Order Date,Status,Total Amount,Items Count");
                        
                        foreach (var order in StoreEngine.Orders)
                        {
                            csv.AppendLine($"{order.Id},{order.CustomerUsername},{order.OrderDate:yyyy-MM-dd HH:mm},{order.Status},{order.TotalAmount:F2},{order.Items?.Count ?? 0}");
                        }
                        
                        System.IO.File.WriteAllText(saveDialog.FileName, csv.ToString());
                        MessageBox.Show($"Orders exported successfully to {saveDialog.FileName}", "Export Complete");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error");
            }
        }
        
        private void ExportOrdersToPDF()
        {
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                    saveDialog.FileName = $"Orders_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var html = new System.Text.StringBuilder();
                        html.AppendLine("<html><head><title>Orders Report</title></head><body>");
                        html.AppendLine($"<h1>Green Life Store - Orders Report</h1>");
                        html.AppendLine($"<p>Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
                        html.AppendLine("<table border='1' style='border-collapse:collapse;width:100%'>");
                        html.AppendLine("<tr><th>Order ID</th><th>Customer</th><th>Date</th><th>Status</th><th>Amount</th><th>Items</th></tr>");
                        
                        foreach (var order in StoreEngine.Orders)
                        {
                            html.AppendLine($"<tr><td>{order.Id}</td><td>{order.CustomerUsername}</td><td>{order.OrderDate:yyyy-MM-dd}</td><td>{order.Status}</td><td>${order.TotalAmount:F2}</td><td>{order.Items?.Count ?? 0}</td></tr>");
                        }
                        
                        html.AppendLine("</table></body></html>");
                        
                        // Simple HTML to PDF conversion (basic implementation)
                        System.IO.File.WriteAllText(saveDialog.FileName.Replace(".pdf", ".html"), html.ToString());
                        MessageBox.Show($"Orders report saved as HTML: {saveDialog.FileName.Replace(".pdf", ".html")}\n\nNote: For PDF conversion, please open the HTML file in a browser and print to PDF.", "Export Complete");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error");
            }
        }
    }
}
