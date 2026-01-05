using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;

namespace WinFormsApp1.Backend
{
    // Concrete implementation of abstract BaseRepository for Products
    public class ProductRepository : BaseRepository<Product>, ISearchable<Product>
    {
        public override bool Save(Product product)
        {
            if (!ValidateEntity(product) || !product.IsValid())
                return false;
                
            return DatabaseService.SaveProduct(product);
        }
        
        public override Product GetById(int id)
        {
            return DatabaseService.GetAllProducts().FirstOrDefault(p => p.Id == id);
        }
        
        public override List<Product> GetAll()
        {
            return DatabaseService.GetAllProducts();
        }
        
        public override bool Delete(int id)
        {
            return DatabaseService.DeleteProduct(id);
        }
        
        public List<Product> Search(string keyword)
        {
            var products = GetAll();
            if (string.IsNullOrEmpty(keyword))
                return products;
                
            return products.Where(p => 
                p.Name.ToLower().Contains(keyword.ToLower()) ||
                p.Category.ToLower().Contains(keyword.ToLower())
            ).ToList();
        }
        
        public List<Product> FilterByCategory(string category)
        {
            return GetAll().Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        
        protected override bool ValidateEntity(Product product)
        {
            return base.ValidateEntity(product) && 
                   !string.IsNullOrEmpty(product.Name) && 
                   product.Price > 0;
        }
    }
    
    // Concrete implementation for Order processing
    public class OrderProcessor : IOrderProcessor
    {
        public bool ProcessOrder(Order order)
        {
            if (order == null || !order.IsValid())
                return false;
                
            // Validate stock availability
            foreach (var item in order.Items)
            {
                var product = DatabaseService.GetAllProducts().FirstOrDefault(p => p.Id == item.ProductId);
                if (product == null || product.Stock < item.Quantity)
                    return false;
            }
            
            // Reduce stock and save order
            foreach (var item in order.Items)
            {
                var product = DatabaseService.GetAllProducts().FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    DatabaseService.SaveProduct(product);
                }
            }
            
            return DatabaseService.SaveOrder(order);
        }
        
        public bool UpdateOrderStatus(int orderId, string status)
        {
            return DatabaseService.UpdateOrderStatus(orderId, status);
        }
        
        public List<Order> GetOrdersByCustomer(string username)
        {
            return DatabaseService.GetAllOrders().Where(o => o.CustomerUsername == username).ToList();
        }
    }
}