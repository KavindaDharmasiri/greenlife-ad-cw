using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using System.Windows.Forms;

namespace WinFormsApp1.Backend
{
    public static class DataExporter
    {
        // Export Orders to CSV
        public static bool ExportOrdersToCSV(string filePath)
        {
            return ExceptionHandler.SafeExecute(() =>
            {
                var csv = new StringBuilder();
                csv.AppendLine("Order ID,Customer,Order Date,Status,Total Amount,Items Count,Items Details");
                
                foreach (var order in StoreEngine.Orders)
                {
                    var itemsDetails = string.Join("; ", order.Items?.Select(i => $"{i.ProductName}({i.Quantity})") ?? new string[0]);
                    csv.AppendLine($"{order.Id},{order.CustomerUsername},{order.OrderDate:yyyy-MM-dd HH:mm},{order.Status},{order.TotalAmount:F2},{order.Items?.Count ?? 0},\"{itemsDetails}\"");
                }
                
                File.WriteAllText(filePath, csv.ToString());
                return true;
            }, false, "CSV Export");
        }

        // Export Products to CSV
        public static bool ExportProductsToCSV(string filePath)
        {
            return ExceptionHandler.SafeExecute(() =>
            {
                var csv = new StringBuilder();
                csv.AppendLine("ID,Name,Category,Price,Discount %,Final Price,Stock,Supplier,Rating,Reviews");
                
                foreach (var product in StoreEngine.Products)
                {
                    csv.AppendLine($"{product.Id},{product.Name},{product.Category},{product.Price:F2},{product.DiscountPercentage:F1},{product.DiscountedPrice:F2},{product.Stock},{product.Supplier},{product.Rating:F1},{product.ReviewCount}");
                }
                
                File.WriteAllText(filePath, csv.ToString());
                return true;
            }, false, "Product CSV Export");
        }

        // Export to JSON
        public static bool ExportToJSON<T>(List<T> data, string filePath)
        {
            return ExceptionHandler.SafeExecute(() =>
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filePath, json);
                return true;
            }, false, "JSON Export");
        }

        // Export to XML
        public static bool ExportOrdersToXML(string filePath)
        {
            return ExceptionHandler.SafeExecute(() =>
            {
                var xml = new XElement("Orders",
                    StoreEngine.Orders.Select(order =>
                        new XElement("Order",
                            new XAttribute("ID", order.Id),
                            new XElement("Customer", order.CustomerUsername),
                            new XElement("OrderDate", order.OrderDate.ToString("yyyy-MM-dd HH:mm:ss")),
                            new XElement("Status", order.Status),
                            new XElement("TotalAmount", order.TotalAmount),
                            new XElement("Items",
                                order.Items?.Select(item =>
                                    new XElement("Item",
                                        new XAttribute("ProductID", item.ProductId),
                                        new XElement("ProductName", item.ProductName),
                                        new XElement("Quantity", item.Quantity),
                                        new XElement("Price", item.Price)
                                    )
                                ) ?? new XElement[0]
                            )
                        )
                    )
                );
                
                xml.Save(filePath);
                return true;
            }, false, "XML Export");
        }

        // Generate comprehensive report
        public static bool GenerateBusinessReport(string filePath)
        {
            return ExceptionHandler.SafeExecute(() =>
            {
                var html = new StringBuilder();
                html.AppendLine("<!DOCTYPE html><html><head><title>Green Life Store - Business Report</title>");
                html.AppendLine("<style>body{font-family:Arial,sans-serif;margin:20px;}table{border-collapse:collapse;width:100%;margin:20px 0;}th,td{border:1px solid #ddd;padding:8px;text-align:left;}th{background-color:#f2f2f2;}.summary{background-color:#e8f5e8;padding:15px;margin:10px 0;border-radius:5px;}</style>");
                html.AppendLine("</head><body>");
                
                html.AppendLine($"<h1>🏪 Green Life Store - Business Report</h1>");
                html.AppendLine($"<p><strong>Generated:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
                
                // Summary Statistics
                var totalOrders = StoreEngine.Orders.Count;
                var totalSales = StoreEngine.Orders.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount);
                var totalProducts = StoreEngine.Products.Count;
                var lowStockCount = StoreEngine.GetLowStockProducts().Count;
                
                html.AppendLine("<div class='summary'>");
                html.AppendLine("<h2>📊 Summary Statistics</h2>");
                html.AppendLine($"<p><strong>Total Orders:</strong> {totalOrders}</p>");
                html.AppendLine($"<p><strong>Total Sales:</strong> Rs {totalSales:F2}</p>");
                html.AppendLine($"<p><strong>Total Products:</strong> {totalProducts}</p>");
                html.AppendLine($"<p><strong>Low Stock Items:</strong> {lowStockCount}</p>");
                html.AppendLine("</div>");
                
                // Top Products by Rating
                html.AppendLine("<h2>⭐ Top Rated Products</h2>");
                html.AppendLine("<table><tr><th>Product</th><th>Rating</th><th>Reviews</th><th>Price</th></tr>");
                var topProducts = StoreEngine.Products.Where(p => p.ReviewCount > 0).OrderByDescending(p => p.Rating).Take(10);
                foreach (var product in topProducts)
                {
                    html.AppendLine($"<tr><td>{product.Name}</td><td>{product.Rating:F1}/5</td><td>{product.ReviewCount}</td><td>Rs {product.DiscountedPrice:F2}</td></tr>");
                }
                html.AppendLine("</table>");
                
                // Recent Orders
                html.AppendLine("<h2>📦 Recent Orders</h2>");
                html.AppendLine("<table><tr><th>Order ID</th><th>Customer</th><th>Date</th><th>Status</th><th>Amount</th></tr>");
                var recentOrders = StoreEngine.Orders.OrderByDescending(o => o.OrderDate).Take(20);
                foreach (var order in recentOrders)
                {
                    html.AppendLine($"<tr><td>#{order.Id}</td><td>{order.CustomerUsername}</td><td>{order.OrderDate:yyyy-MM-dd}</td><td>{order.Status}</td><td>Rs {order.TotalAmount:F2}</td></tr>");
                }
                html.AppendLine("</table>");
                
                html.AppendLine("</body></html>");
                
                File.WriteAllText(filePath, html.ToString());
                return true;
            }, false, "Business Report Generation");
        }
    }
}