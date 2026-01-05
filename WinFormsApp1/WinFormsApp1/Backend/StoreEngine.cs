using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1.Backend
{
    public static class StoreEngine
    {
        public static List<Product> Products
        {
            get
            {
                try
                {
                    using var context = new StoreDbContext();
                    var products = context.Products.ToList();
                    System.Diagnostics.Debug.WriteLine($"Database returned {products.Count} products");
                    
                    if (!products.Any())
                    {
                        var errorMsg = "No products found in database. Please add products first.";
                        System.Windows.Forms.MessageBox.Show(errorMsg, "No Products", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    }
                    
                    return products;
                }
                catch (Exception ex)
                {
                    var errorMsg = $"Database connection failed: {ex.Message}\n\nPlease check:\n- MySQL server is running\n- Database 'greenlife' exists\n- Connection string is correct";
                    System.Windows.Forms.MessageBox.Show(errorMsg, "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                    return new List<Product>();
                }
            }
        }
        
        public static List<Customer> Customers
        {
            get
            {
                try
                {
                    using var context = new StoreDbContext();
                    return context.Users.OfType<Customer>().ToList();
                }
                catch
                {
                    return new List<Customer>();
                }
            }
        }
        
        public static List<Order> Orders
        {
            get
            {
                try
                {
                    using var context = new StoreDbContext();
                    return context.Orders.Include(o => o.Items).ToList();
                }
                catch
                {
                    return new List<Order>();
                }
            }
        }
        
        public static List<Review> Reviews
        {
            get
            {
                try
                {
                    using var context = new StoreDbContext();
                    return context.Reviews.Include(r => r.Product).ToList();
                }
                catch
                {
                    return new List<Review>();
                }
            }
        }

        public static List<Product> LinearSearch(string keyword)
        {
            return SearchEngine.LinearSearch(Products, keyword);
        }
        
        public static List<Product> SearchByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return Products.Where(p => p.DiscountedPrice >= minPrice && p.DiscountedPrice <= maxPrice).ToList();
        }
        
        public static List<Product> GetLowStockProducts()
        {
            return Products.Where(p => p.Stock <= p.LowStockThreshold).ToList();
        }
        
        public static bool AddProduct(Product product)
        {
            try
            {
                using var context = new StoreDbContext();
                context.Products.Add(product);
                return context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Failed to add product: {ex.Message}", "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
        
        public static bool UpdateProduct(Product product)
        {
            try
            {
                using var context = new StoreDbContext();
                context.Products.Update(product);
                return context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Failed to update product: {ex.Message}", "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
        
        public static bool DeleteProduct(int productId)
        {
            try
            {
                using var context = new StoreDbContext();
                var product = context.Products.Find(productId);
                if (product != null)
                {
                    context.Products.Remove(product);
                    return context.SaveChanges() > 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Failed to delete product: {ex.Message}", "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
        
        public static bool ProcessOrder(Order order)
        {
            try
            {
                using var context = new StoreDbContext();
                context.Orders.Add(order);
                return context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        
        public static bool UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                using var context = new StoreDbContext();
                var order = context.Orders.Find(orderId);
                if (order != null)
                {
                    order.Status = status;
                    return context.SaveChanges() > 0;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        
        public static List<Order> GetCustomerOrders(string username)
        {
            try
            {
                using var context = new StoreDbContext();
                return context.Orders.Include(o => o.Items).Where(o => o.CustomerUsername == username).ToList();
            }
            catch
            {
                return new List<Order>();
            }
        }
        
        public static bool AddReview(Review review)
        {
            try
            {
                using var context = new StoreDbContext();
                context.Reviews.Add(review);
                
                // Update product rating
                var product = context.Products.Find(review.ProductId);
                if (product != null)
                {
                    product.AddRating(review.Rating);
                    context.Products.Update(product);
                }
                
                return context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        
        public static bool AddOrderReview(OrderReview orderReview)
        {
            try
            {
                using var context = new StoreDbContext();
                
                // Check if review already exists
                var existingReview = context.OrderReviews.FirstOrDefault(r => r.OrderId == orderReview.OrderId);
                if (existingReview != null)
                {
                    return false; // Order already reviewed
                }
                
                context.OrderReviews.Add(orderReview);
                return context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        
        public static OrderReview GetOrderReview(int orderId)
        {
            try
            {
                using var context = new StoreDbContext();
                return context.OrderReviews.FirstOrDefault(r => r.OrderId == orderId);
            }
            catch
            {
                return null;
            }
        }
        
        public static List<Review> GetProductReviews(int productId)
        {
            try
            {
                using var context = new StoreDbContext();
                return context.Reviews.Where(r => r.ProductId == productId).OrderByDescending(r => r.ReviewDate).ToList();
            }
            catch
            {
                return new List<Review>();
            }
        }
    }
}