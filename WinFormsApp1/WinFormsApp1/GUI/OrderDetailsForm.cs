using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class OrderDetailsForm : Form
    {
        private Order order;
        
        public OrderDetailsForm(Order selectedOrder)
        {
            order = selectedOrder;
            InitializeComponent();
            LoadOrderDetails();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = $"Order Details - #{order.Id}";
            
            var lblTitle = new Label
            {
                Text = $"Order #{order.Id} Details",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(500, 30),
                Location = new Point(50, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            // Order Info Panel
            var orderInfoPanel = new Panel
            {
                Size = new Size(520, 120),
                Location = new Point(40, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 249, 250)
            };
            
            var lblCustomer = new Label
            {
                Text = $"Customer: {order.CustomerUsername}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 20),
                Location = new Point(10, 10)
            };
            
            var lblOrderDate = new Label
            {
                Text = $"Order Date: {order.OrderDate:yyyy-MM-dd HH:mm}",
                Size = new Size(250, 20),
                Location = new Point(10, 35)
            };
            
            var lblStatus = new Label
            {
                Text = $"Status: {order.Status}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 20),
                Location = new Point(10, 60),
                ForeColor = GetStatusColor(order.Status)
            };
            
            var lblTotal = new Label
            {
                Text = $"Total Amount: {order.TotalAmount:C}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 25),
                Location = new Point(10, 85),
                ForeColor = Color.FromArgb(46, 204, 113)
            };
            
            orderInfoPanel.Controls.AddRange(new Control[] { lblCustomer, lblOrderDate, lblStatus, lblTotal });
            
            // Items Label
            var lblItems = new Label
            {
                Text = "Order Items:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(150, 25),
                Location = new Point(40, 200)
            };
            
            // Items DataGridView
            var dgvItems = new DataGridView
            {
                Size = new Size(520, 200),
                Location = new Point(40, 230),
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            // Close Button
            var btnClose = new Button
            {
                Text = "CLOSE",
                Size = new Size(100, 35),
                Location = new Point(250, 450),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            
            this.Controls.AddRange(new Control[] { lblTitle, orderInfoPanel, lblItems, dgvItems, btnClose });
            
            // Load items data
            if (order.Items != null && order.Items.Any())
            {
                dgvItems.DataSource = order.Items.Select(item => new
                {
                    Product = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price.ToString("C"),
                    Total = (item.Price * item.Quantity).ToString("C")
                }).ToList();
            }
            else
            {
                dgvItems.DataSource = new[] { new { Product = "No items found", Quantity = 0, UnitPrice = "$0.00", Total = "$0.00" } };
            }
        }
        
        private void LoadOrderDetails()
        {
            // Additional loading logic if needed
        }
        
        private Color GetStatusColor(string status)
        {
            return status switch
            {
                "Pending" => Color.FromArgb(230, 126, 34),
                "Shipped" => Color.FromArgb(52, 152, 219),
                "Delivered" => Color.FromArgb(46, 204, 113),
                _ => Color.Black
            };
        }
    }
}