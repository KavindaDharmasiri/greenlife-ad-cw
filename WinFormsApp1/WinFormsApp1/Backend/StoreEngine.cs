using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public static class StoreEngine
    {
        public static List<Product> Products => DatabaseService.GetAllProducts();
        public static List<Customer> Customers => DatabaseService.GetAllCustomers();
        public static List<Order> Orders => DatabaseService.GetAllOrders();

        public static List<Product> LinearSearch(string keyword)
        {
            var products = Products;
            if (string.IsNullOrEmpty(keyword))
                return products;
                
            return products.Where(p => 
                p.Name.ToLower().Contains(keyword.ToLower()) ||
                p.Category.ToLower().Contains(keyword.ToLower())
            ).ToList();
        }
        
        public static List<Product> SearchByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList();
        }
        
        public static List<Product> GetLowStockProducts()
        {
            return Products.Where(p => p.Stock <= p.LowStockThreshold).ToList();
        }
        
        public static bool AddProduct(Product product)
        {
            return DatabaseService.SaveProduct(product);
        }
        
        public static bool UpdateProduct(Product product)
        {
            return DatabaseService.SaveProduct(product);
        }
        
        public static bool DeleteProduct(int productId)
        {
            return DatabaseService.DeleteProduct(productId);
        }
        
        public static bool UpdateOrderStatus(int orderId, string status)
        {
            return DatabaseService.UpdateOrderStatus(orderId, status);
        }
    }
}