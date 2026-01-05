using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class CustomerForm : Form
    {
        private Customer currentCustomer;
        private Panel headerPanel, contentPanel;
        private Label welcomeLabel;
        private Button btnSearch, btnCart, btnOrders, btnProfile, btnLogout;
        private TextBox txtSearch;
        private DataGridView dgvProducts;
        
        public CustomerForm(Customer customer)
        {
            currentCustomer = customer;
            InitializeComponent();
            LoadProducts();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Green Life Store - Customer Portal";
            
            // Header Panel
            headerPanel = new Panel
            {
                Size = new Size(900, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(46, 204, 113)
            };
            
            welcomeLabel = new Label
            {
                Text = $"Welcome, {currentCustomer.FullName}!",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(400, 30),
                Location = new Point(20, 25)
            };
            
            btnLogout = new Button
            {
                Text = "Logout",
                Size = new Size(80, 30),
                Location = new Point(800, 25),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();
            
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(btnLogout);
            
            // Content Panel
            contentPanel = new Panel
            {
                Size = new Size(900, 520),
                Location = new Point(0, 80),
                BackColor = Color.White
            };
            
            // Search Panel
            var searchPanel = new Panel
            {
                Size = new Size(860, 60),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(240, 240, 240)
            };
            
            txtSearch = new TextBox
            {
                Size = new Size(300, 25),
                Location = new Point(20, 18),
                Font = new Font("Segoe UI", 10)
            };
            
            btnSearch = new Button
            {
                Text = "Search Products",
                Size = new Size(120, 25),
                Location = new Point(340, 18),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;
            
            btnCart = new Button
            {
                Text = "View Cart",
                Size = new Size(100, 25),
                Location = new Point(480, 18),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCart.FlatAppearance.BorderSize = 0;
            
            btnOrders = new Button
            {
                Text = "My Orders",
                Size = new Size(100, 25),
                Location = new Point(600, 18),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOrders.FlatAppearance.BorderSize = 0;
            
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnCart);
            searchPanel.Controls.Add(btnOrders);
            
            // Products Grid
            dgvProducts = new DataGridView
            {
                Size = new Size(860, 400),
                Location = new Point(20, 100),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            contentPanel.Controls.Add(searchPanel);
            contentPanel.Controls.Add(dgvProducts);
            
            this.Controls.Add(headerPanel);
            this.Controls.Add(contentPanel);
        }
        
        private void LoadProducts()
        {
            dgvProducts.DataSource = StoreEngine.Products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Category,
                Price = p.Price.ToString("C"),
                p.Stock
            }).ToList();
        }
        
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var results = StoreEngine.LinearSearch(txtSearch.Text);
                dgvProducts.DataSource = results.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    Price = p.Price.ToString("C"),
                    p.Stock
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}