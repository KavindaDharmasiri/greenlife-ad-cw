using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class CustomerForm : Form
    {
        private Customer currentCustomer;
        private TabControl tabControl;
        private DataGridView dgvProducts, dgvCart, dgvOrders;
        private TextBox txtSearch, txtMinPrice, txtMaxPrice;
        private ComboBox cmbCategory;
        private List<CartItem> cartItems = new List<CartItem>();
        
        public CustomerForm(Customer customer)
        {
            currentCustomer = customer;
            InitializeComponent();
            LoadData();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Green Life Store - Customer Portal";
            
            // Header with logout
            var headerPanel = new Panel
            {
                Size = new Size(1000, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(46, 204, 113)
            };
            
            var welcomeLabel = new Label
            {
                Text = $"Welcome, {currentCustomer.FullName}!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(400, 30),
                Location = new Point(20, 15)
            };
            
            var btnLogout = new Button
            {
                Text = "Logout",
                Size = new Size(80, 30),
                Location = new Point(900, 15),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(btnLogout);
            
            // Tab Control
            tabControl = new TabControl
            {
                Size = new Size(980, 620),
                Location = new Point(10, 70)
            };
            
            CreateProductsTab();
            CreateCartTab();
            CreateOrdersTab();
            CreateProfileTab();
            
            this.Controls.Add(headerPanel);
            this.Controls.Add(tabControl);
        }
        
        private void CreateProductsTab()
        {
            var productsTab = new TabPage("🛍️ Products");
            
            // Search controls
            var searchPanel = new Panel { Size = new Size(950, 120), Location = new Point(10, 10), BackColor = Color.FromArgb(240, 240, 240) };
            
            txtSearch = new TextBox { Size = new Size(200, 25), Location = new Point(10, 15), PlaceholderText = "Search products..." };
            
            cmbCategory = new ComboBox { Size = new Size(120, 25), Location = new Point(220, 15), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new[] { "All Categories", "Electronics", "Clothing", "Books", "Home" });
            cmbCategory.SelectedIndex = 0;
            
            txtMinPrice = new TextBox { Size = new Size(80, 25), Location = new Point(350, 15), PlaceholderText = "Min Price" };
            txtMaxPrice = new TextBox { Size = new Size(80, 25), Location = new Point(440, 15), PlaceholderText = "Max Price" };
            
            var cmbSort = new ComboBox { Size = new Size(120, 25), Location = new Point(530, 15), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSort.Items.AddRange(new[] { "Sort by Name", "Sort by Price", "Sort by Rating", "Sort by Stock" });
            cmbSort.SelectedIndex = 0;
            
            var chkInStock = new CheckBox { Text = "In Stock Only", Size = new Size(100, 25), Location = new Point(660, 15) };
            
            var btnSearch = new Button
            {
                Text = "🔍 Search",
                Size = new Size(80, 25),
                Location = new Point(10, 50),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => PerformAdvancedSearch(cmbSort.SelectedIndex, chkInStock.Checked);
            
            var btnClearSearch = new Button
            {
                Text = "🔄 Clear",
                Size = new Size(80, 25),
                Location = new Point(100, 50),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.Click += (s, e) => {
                txtSearch.Clear();
                txtMinPrice.Clear();
                txtMaxPrice.Clear();
                cmbCategory.SelectedIndex = 0;
                cmbSort.SelectedIndex = 0;
                chkInStock.Checked = false;
                LoadProducts();
            };
            
            var btnAddToCart = new Button
            {
                Text = "🛒 Add to Cart",
                Size = new Size(100, 25),
                Location = new Point(200, 50),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.Click += BtnAddToCart_Click;
            
            var btnReview = new Button
            {
                Text = "⭐ Rate Product",
                Size = new Size(100, 25),
                Location = new Point(310, 50),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReview.FlatAppearance.BorderSize = 0;
            btnReview.Click += BtnReview_Click;
            
            searchPanel.Controls.AddRange(new Control[] { 
                txtSearch, cmbCategory, txtMinPrice, txtMaxPrice, cmbSort, chkInStock,
                btnSearch, btnClearSearch, btnAddToCart, btnReview 
            });
            
            // Products grid
            dgvProducts = new DataGridView
            {
                Size = new Size(950, 450),
                Location = new Point(10, 140),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };
            
            productsTab.Controls.Add(searchPanel);
            productsTab.Controls.Add(dgvProducts);
            tabControl.TabPages.Add(productsTab);
        }
        
        private void CreateCartTab()
        {
            var cartTab = new TabPage("🛒 Shopping Cart");
            
            var btnRemove = new Button
            {
                Text = "❌ Remove Item",
                Size = new Size(120, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += BtnRemoveFromCart_Click;
            
            var btnPlaceOrder = new Button
            {
                Text = "✅ Place Order",
                Size = new Size(120, 30),
                Location = new Point(140, 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPlaceOrder.FlatAppearance.BorderSize = 0;
            btnPlaceOrder.Click += BtnPlaceOrder_Click;
            
            var btnClearCart = new Button
            {
                Text = "🗑️ Clear Cart",
                Size = new Size(120, 30),
                Location = new Point(270, 10),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Click += (s, e) => {
                if (MessageBox.Show("Clear all items from cart?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cartItems.Clear();
                    LoadCart();
                }
            };
            
            dgvCart = new DataGridView
            {
                Size = new Size(950, 520),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            cartTab.Controls.AddRange(new Control[] { btnRemove, btnPlaceOrder, btnClearCart, dgvCart });
            tabControl.TabPages.Add(cartTab);
        }
        
        private void CreateOrdersTab()
        {
            var ordersTab = new TabPage("Track Orders");
            
            var btnRefresh = new Button
            {
                Text = "🔄 Refresh Orders",
                Size = new Size(130, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadOrders();
            
            var btnViewDetails = new Button
            {
                Text = "📋 View Details",
                Size = new Size(130, 30),
                Location = new Point(150, 10),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.Click += (s, e) => {
                if (dgvOrders.SelectedRows.Count > 0)
                {
                    var orderId = (int)dgvOrders.SelectedRows[0].Cells["OrderID"].Value;
                    var order = StoreEngine.Orders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null)
                    {
                        using (var detailsForm = new OrderDetailsForm(order))
                        {
                            detailsForm.ShowDialog();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select an order to view details.", "Selection Required");
                }
            };
            
            var btnRateOrder = new Button
            {
                Text = "⭐ Rate Order",
                Size = new Size(130, 30),
                Location = new Point(290, 10),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRateOrder.FlatAppearance.BorderSize = 0;
            btnRateOrder.Click += (s, e) => {
                if (dgvOrders.SelectedRows.Count > 0)
                {
                    var orderId = (int)dgvOrders.SelectedRows[0].Cells["OrderID"].Value;
                    var order = StoreEngine.Orders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null && order.Status == "Delivered")
                    {
                        using (var ratingForm = new OrderRatingForm(order, currentCustomer))
                        {
                            ratingForm.ShowDialog();
                        }
                    }
                    else if (order?.Status != "Delivered")
                    {
                        MessageBox.Show("You can only rate delivered orders.", "Rating Not Available");
                    }
                }
                else
                {
                    MessageBox.Show("Please select an order to rate.", "Selection Required");
                }
            };
            
            dgvOrders = new DataGridView
            {
                Size = new Size(950, 520),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };
            
            ordersTab.Controls.AddRange(new Control[] { btnRefresh, btnViewDetails, btnRateOrder, dgvOrders });
            tabControl.TabPages.Add(ordersTab);
        }
        
        private void CreateProfileTab()
        {
            var profileTab = new TabPage("Profile");
            
            var txtFullName = new TextBox { Size = new Size(250, 25), Location = new Point(150, 50), Text = currentCustomer.FullName };
            var txtEmail = new TextBox { Size = new Size(250, 25), Location = new Point(150, 90), Text = currentCustomer.Email };
            var txtAddress = new TextBox { Size = new Size(250, 25), Location = new Point(150, 130), Text = currentCustomer.Address };
            var txtPhone = new TextBox { Size = new Size(250, 25), Location = new Point(150, 170), Text = currentCustomer.Phone };
            
            var btnUpdate = new Button
            {
                Text = "Update Profile",
                Size = new Size(120, 35),
                Location = new Point(150, 220),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += (s, e) => {
                currentCustomer.FullName = txtFullName.Text;
                currentCustomer.Email = txtEmail.Text;
                currentCustomer.Address = txtAddress.Text;
                currentCustomer.Phone = txtPhone.Text;
                MessageBox.Show("Profile updated successfully!", "Success");
            };
            
            profileTab.Controls.AddRange(new Control[] {
                new Label { Text = "Full Name:", Location = new Point(50, 53) },
                txtFullName,
                new Label { Text = "Email:", Location = new Point(50, 93) },
                txtEmail,
                new Label { Text = "Address:", Location = new Point(50, 133) },
                txtAddress,
                new Label { Text = "Phone:", Location = new Point(50, 173) },
                txtPhone,
                btnUpdate
            });
            
            tabControl.TabPages.Add(profileTab);
        }
        
        private void LoadData()
        {
            LoadProducts();
            LoadCart();
            LoadOrders();
        }
        
        private void LoadProducts()
        {
            try
            {
                var products = StoreEngine.Products;
                System.Diagnostics.Debug.WriteLine($"Loading {products.Count} products");
                
                if (!products.Any())
                {
                    MessageBox.Show("No products found in database. Please add some products first.", "No Products");
                    return;
                }
                
                dgvProducts.DataSource = products.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    OriginalPrice = "Rs " + p.Price.ToString("F2"),
                    Discount = p.DiscountPercentage > 0 ? $"{p.DiscountPercentage}%" : "None",
                    FinalPrice = "Rs " + p.DiscountedPrice.ToString("F2"),
                    p.Stock,
                    Rating = p.Rating > 0 ? $"{p.Rating:F1}/5 ({p.ReviewCount})" : "No reviews"
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error");
            }
        }
        
        private void BtnReview_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                var product = StoreEngine.Products.FirstOrDefault(p => p.Id == id);
                
                if (product != null)
                {
                    using (var reviewForm = new ReviewForm(product, currentCustomer))
                    {
                        if (reviewForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts(); // Refresh to show updated rating
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to review.", "Selection Required");
            }
        }
        
        private void LoadCart()
        {
            dgvCart.DataSource = cartItems.Select(c => new
            {
                c.ProductId,
                c.ProductName,
                c.Price,
                c.Quantity,
                Total = "Rs " + (c.Price * c.Quantity).ToString("F2")
            }).ToList();
        }
        
        private void LoadOrders()
        {
            var customerOrders = StoreEngine.Orders.Where(o => o.CustomerUsername == currentCustomer.Username).OrderByDescending(o => o.OrderDate);
            dgvOrders.DataSource = customerOrders.Select(o => {
                var review = StoreEngine.GetOrderReview(o.Id);
                return new
                {
                    OrderID = o.Id,
                    OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                    Status = o.Status,
                    Items = o.Items?.Count ?? 0,
                    TotalAmount = "Rs " + o.TotalAmount.ToString("F2"),
                    Review = review != null ? $"{review.Rating}/5 ⭐" : "Not Reviewed"
                };
            }).ToList();
        }
        
        private void PerformAdvancedSearch(int sortIndex, bool inStockOnly)
        {
            ExceptionHandler.SafeExecute(() => {
                var criteria = new SearchCriteria
                {
                    Name = txtSearch.Text,
                    Category = cmbCategory.SelectedIndex > 0 ? cmbCategory.Text : null,
                    InStock = inStockOnly ? true : null
                };
                
                if (ValidationHelper.IsValidPrice(txtMinPrice.Text, out decimal minPrice))
                    criteria.MinPrice = minPrice;
                    
                if (ValidationHelper.IsValidPrice(txtMaxPrice.Text, out decimal maxPrice))
                    criteria.MaxPrice = maxPrice;
                
                var results = SearchEngine.AdvancedFilter(StoreEngine.Products, criteria);
                
                // Apply sorting
                var sortCriteria = (SortCriteria)sortIndex;
                results = SearchEngine.SortProducts(results, sortCriteria, false); // Descending order
                
                dgvProducts.DataSource = results.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    OriginalPrice = "Rs " + p.Price.ToString("F2"),
                    Discount = p.DiscountPercentage > 0 ? $"{p.DiscountPercentage}%" : "None",
                    FinalPrice = "Rs " + p.DiscountedPrice.ToString("F2"),
                    p.Stock,
                    Rating = p.Rating > 0 ? $"{p.Rating:F1}/5 ({p.ReviewCount})" : "No reviews"
                }).ToList();
                
                MessageBox.Show($"Found {results.Count} product(s) matching your criteria.", "Search Results");
            }, "Advanced Search");
        }
        
        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var id = (int)dgvProducts.SelectedRows[0].Cells["Id"].Value;
                var product = StoreEngine.Products.FirstOrDefault(p => p.Id == id);
                
                if (product != null && product.Stock > 0)
                {
                    // Ask for quantity
                    string input = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Enter quantity for {product.Name}:\n(Available: {product.Stock})\nPrice: Rs {product.DiscountedPrice:F2}", 
                        "Add to Cart", "1");
                    
                    if (int.TryParse(input, out int quantity) && quantity > 0)
                    {
                        if (quantity <= product.Stock)
                        {
                            var existingItem = cartItems.FirstOrDefault(c => c.ProductId == id);
                            if (existingItem != null)
                            {
                                existingItem.Quantity += quantity;
                            }
                            else
                            {
                                cartItems.Add(new CartItem
                                {
                                    ProductId = id,
                                    ProductName = product.Name,
                                    Price = product.DiscountedPrice,
                                    Quantity = quantity
                                });
                            }
                            LoadCart();
                            MessageBox.Show($"{quantity} x {product.Name} added to cart!\nTotal: Rs {(product.DiscountedPrice * quantity):F2}", "Success");
                        }
                        else
                        {
                            MessageBox.Show($"Only {product.Stock} items available!", "Error");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Product out of stock!", "Error");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to add to cart.", "Selection Required");
            }
        }
        
        private void BtnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                var productId = (int)dgvCart.SelectedRows[0].Cells["ProductId"].Value;
                cartItems.RemoveAll(c => c.ProductId == productId);
                LoadCart();
            }
        }
        
        private void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cartItems.Any())
            {
                // Check stock availability for all items
                foreach (var cartItem in cartItems)
                {
                    var product = StoreEngine.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                    if (product == null || product.Stock < cartItem.Quantity)
                    {
                        MessageBox.Show($"Insufficient stock for {cartItem.ProductName}. Available: {product?.Stock ?? 0}, Required: {cartItem.Quantity}", "Stock Error");
                        return;
                    }
                }
                
                // Reduce stock for all items
                foreach (var cartItem in cartItems)
                {
                    var product = StoreEngine.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                    if (product != null)
                    {
                        product.Stock -= cartItem.Quantity;
                        StoreEngine.UpdateProduct(product); // Save to database
                    }
                }
                
                var totalAmount = cartItems.Sum(c => c.Price * c.Quantity);
                var order = new Order
                {
                    CustomerUsername = currentCustomer.Username,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    TotalAmount = totalAmount,
                    Items = cartItems.Select(c => new OrderItem
                    {
                        ProductId = c.ProductId,
                        ProductName = c.ProductName,
                        Quantity = c.Quantity,
                        Price = c.Price
                    }).ToList()
                };
                
                // Save order to database
                StoreEngine.ProcessOrder(order);
                
                cartItems.Clear();
                LoadCart();
                LoadOrders();
                LoadProducts(); // Refresh products to show updated stock
                
                MessageBox.Show($"Order placed successfully! Total: Rs {totalAmount:F2}\nStock has been updated.", "Success");
            }
            else
            {
                MessageBox.Show("Cart is empty!", "Error");
            }
        }
    }
    
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}