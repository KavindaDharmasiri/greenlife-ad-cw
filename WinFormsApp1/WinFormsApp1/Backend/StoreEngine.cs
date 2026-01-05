using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public static class StoreEngine
    {
        private static ProductRepository productRepo = new ProductRepository();
        private static OrderProcessor orderProcessor = new OrderProcessor();
        private static List<Review> reviews = new List<Review>();
        
        public static List<Product> Products => productRepo.GetAll();
        public static List<Customer> Customers => DatabaseService.GetAllCustomers();
        public static List<Order> Orders => DatabaseService.GetAllOrders();
        public static List<Review> Reviews => reviews;

        public static List<Product> LinearSearch(string keyword)
        {
            return productRepo.Search(keyword);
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
            return productRepo.Save(product);
        }
        
        public static bool UpdateProduct(Product product)
        {
            return productRepo.Save(product);
        }
        
        public static bool DeleteProduct(int productId)
        {
            return productRepo.Delete(productId);
        }
        
        public static bool ProcessOrder(Order order)
        {
            return orderProcessor.ProcessOrder(order);
        }
        
        public static bool UpdateOrderStatus(int orderId, string status)
        {
            return orderProcessor.UpdateOrderStatus(orderId, status);
        }
        
        public static List<Order> GetCustomerOrders(string username)
        {
            return orderProcessor.GetOrdersByCustomer(username);
        }
        
        public static bool AddReview(Review review)
        {
            if (review.IsValid())
            {
                review.Id = reviews.Count > 0 ? reviews.Max(r => r.Id) + 1 : 1;
                review.ReviewDate = DateTime.Now;
                reviews.Add(review);
                
                // Update product rating
                var product = Products.FirstOrDefault(p => p.Id == review.ProductId);
                if (product != null)
                {
                    product.AddRating(review.Rating);
                    UpdateProduct(product);
                }
                return true;
            }
            return false;
        }
        
        public static List<Review> GetProductReviews(int productId)
        {
            return reviews.Where(r => r.ProductId == productId).OrderByDescending(r => r.ReviewDate).ToList();
        }
    }
}