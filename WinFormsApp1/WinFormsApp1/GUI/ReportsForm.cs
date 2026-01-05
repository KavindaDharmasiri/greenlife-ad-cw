using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using System.Text;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class ReportsForm : Form
    {
        private TabControl tabControl;
        private DataGridView dgvSalesReport, dgvStockReport, dgvCustomerHistory;
        
        public ReportsForm()
        {
            InitializeComponent();
            LoadReports();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Reports & Analytics";
            
            tabControl = new TabControl { Size = new Size(880, 550), Location = new Point(10, 10) };
            
            CreateSalesReportTab();
            CreateStockReportTab();
            CreateCustomerHistoryTab();
            
            this.Controls.Add(tabControl);
        }
        
        private void CreateSalesReportTab()
        {
            var salesTab = new TabPage("Sales Report");
            
            var btnExportSales = new Button
            {
                Text = "Export CSV",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportSales.Click += (s, e) => ExportToCSV(dgvSalesReport, "SalesReport");
            
            dgvSalesReport = new DataGridView
            {
                Size = new Size(850, 470),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                ReadOnly = true
            };
            
            salesTab.Controls.Add(btnExportSales);
            salesTab.Controls.Add(dgvSalesReport);
            tabControl.TabPages.Add(salesTab);
        }
        
        private void CreateStockReportTab()
        {
            var stockTab = new TabPage("Stock Report");
            
            var btnExportStock = new Button
            {
                Text = "Export CSV",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportStock.Click += (s, e) => ExportToCSV(dgvStockReport, "StockReport");
            
            dgvStockReport = new DataGridView
            {
                Size = new Size(850, 470),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                ReadOnly = true
            };
            
            stockTab.Controls.Add(btnExportStock);
            stockTab.Controls.Add(dgvStockReport);
            tabControl.TabPages.Add(stockTab);
        }
        
        private void CreateCustomerHistoryTab()
        {
            var historyTab = new TabPage("Customer History");
            
            var btnExportHistory = new Button
            {
                Text = "Export CSV",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportHistory.Click += (s, e) => ExportToCSV(dgvCustomerHistory, "CustomerHistory");
            
            dgvCustomerHistory = new DataGridView
            {
                Size = new Size(850, 470),
                Location = new Point(10, 50),
                AllowUserToAddRows = false,
                ReadOnly = true
            };
            
            historyTab.Controls.Add(btnExportHistory);
            historyTab.Controls.Add(dgvCustomerHistory);
            tabControl.TabPages.Add(historyTab);
        }
        
        private void LoadReports()
        {
            LoadSalesReport();
            LoadStockReport();
            LoadCustomerHistory();
        }
        
        private void LoadSalesReport()
        {
            try
            {
                var salesData = StoreEngine.Orders
                    .Where(o => o.Status == "Delivered")
                    .GroupBy(o => o.OrderDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key.ToString("yyyy-MM-dd"),
                        OrderCount = g.Count(),
                        TotalSales = g.Sum(o => o.TotalAmount),
                        AvgOrderValue = g.Average(o => o.TotalAmount),
                        Revenue = g.Sum(o => o.TotalAmount).ToString("C")
                    })
                    .OrderByDescending(x => x.Date)
                    .ToList();
                
                if (!salesData.Any())
                {
                    salesData.Add(new { Date = "No Data", OrderCount = 0, TotalSales = 0m, AvgOrderValue = 0m, Revenue = "$0.00" });
                }
                
                dgvSalesReport.DataSource = salesData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales report: {ex.Message}", "Error");
            }
        }
        
        private void LoadStockReport()
        {
            try
            {
                var stockData = StoreEngine.Products.Select(p => new
                {
                    ProductName = p.Name,
                    Category = p.Category,
                    CurrentStock = p.Stock,
                    LowStockThreshold = p.LowStockThreshold,
                    StockStatus = p.Stock <= p.LowStockThreshold ? "⚠️ LOW STOCK" : "✅ OK",
                    UnitPrice = p.Price.ToString("C"),
                    StockValue = (p.Stock * p.Price).ToString("C"),
                    Supplier = p.Supplier ?? "N/A"
                }).OrderBy(p => p.CurrentStock).ToList();
                
                if (!stockData.Any())
                {
                    stockData.Add(new { ProductName = "No Products", Category = "N/A", CurrentStock = 0, LowStockThreshold = 0, StockStatus = "N/A", UnitPrice = "$0.00", StockValue = "$0.00", Supplier = "N/A" });
                }
                
                dgvStockReport.DataSource = stockData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stock report: {ex.Message}", "Error");
            }
        }
        
        private void LoadCustomerHistory()
        {
            try
            {
                var customerData = StoreEngine.Customers.Select(c => new
                {
                    Username = c.Username,
                    CustomerName = c.FullName ?? "N/A",
                    Email = c.Email ?? "N/A",
                    TotalOrders = StoreEngine.Orders.Count(o => o.CustomerUsername == c.Username),
                    CompletedOrders = StoreEngine.Orders.Count(o => o.CustomerUsername == c.Username && o.Status == "Delivered"),
                    PendingOrders = StoreEngine.Orders.Count(o => o.CustomerUsername == c.Username && o.Status != "Delivered"),
                    TotalSpent = StoreEngine.Orders
                        .Where(o => o.CustomerUsername == c.Username && o.Status == "Delivered")
                        .Sum(o => o.TotalAmount).ToString("C"),
                    AvgOrderValue = StoreEngine.Orders
                        .Where(o => o.CustomerUsername == c.Username && o.Status == "Delivered")
                        .DefaultIfEmpty()
                        .Average(o => o?.TotalAmount ?? 0).ToString("C"),
                    LastOrderDate = StoreEngine.Orders
                        .Where(o => o.CustomerUsername == c.Username)
                        .OrderByDescending(o => o.OrderDate)
                        .FirstOrDefault()?.OrderDate.ToString("yyyy-MM-dd") ?? "Never",
                    CustomerStatus = StoreEngine.Orders.Any(o => o.CustomerUsername == c.Username) ? "🟢 Active" : "🔴 Inactive"
                }).OrderByDescending(c => c.TotalOrders).ToList();
                
                if (!customerData.Any())
                {
                    customerData.Add(new { Username = "No Customers", CustomerName = "N/A", Email = "N/A", TotalOrders = 0, CompletedOrders = 0, PendingOrders = 0, TotalSpent = "$0.00", AvgOrderValue = "$0.00", LastOrderDate = "Never", CustomerStatus = "N/A" });
                }
                
                dgvCustomerHistory.DataSource = customerData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customer history: {ex.Message}", "Error");
            }
        }
        
        private void ExportToCSV(DataGridView dgv, string fileName)
        {
            try
            {
                var csv = new StringBuilder();
                
                // Headers
                var headers = dgv.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
                csv.AppendLine(string.Join(",", headers));
                
                // Data
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "");
                        csv.AppendLine(string.Join(",", values));
                    }
                }
                
                var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{fileName}_{DateTime.Now:yyyyMMdd}.csv");
                File.WriteAllText(filePath, csv.ToString());
                
                MessageBox.Show($"Report exported to: {filePath}", "Export Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error");
            }
        }
    }
}