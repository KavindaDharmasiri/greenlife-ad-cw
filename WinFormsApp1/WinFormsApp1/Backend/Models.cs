using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public abstract class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public abstract string UserType { get; }
    }
    
    public class Admin : User
    {
        public override string UserType => "Admin";
        public string AdminLevel { get; set; }
    }
    
    public class Customer : User
    {
        public override string UserType => "Customer";
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
    }
    
    public class Product : BaseEntity, IRatable
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercentage { get; set; } = 0;
        public decimal DiscountedPrice => Price - (Price * DiscountPercentage / 100);
        public int Stock { get; set; }
        public string Supplier { get; set; }
        public int LowStockThreshold { get; set; } = 10;
        public decimal Rating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;
        
        public override bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && Price > 0 && Stock >= 0;
        }
        
        public override string GetDisplayName()
        {
            if (DiscountPercentage > 0)
                return $"{Name} - {Price:C} ({DiscountPercentage}% OFF = {DiscountedPrice:C})";
            return $"{Name} - {Price:C}";
        }
        
        public void AddRating(int rating)
        {
            if (rating >= 1 && rating <= 5)
            {
                var totalRating = (Rating * ReviewCount) + rating;
                ReviewCount++;
                Rating = totalRating / ReviewCount;
            }
        }
    }
    
    public class Order : BaseEntity
    {
        public string CustomerUsername { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
        
        public override bool IsValid()
        {
            return !string.IsNullOrEmpty(CustomerUsername) && TotalAmount > 0 && Items.Any();
        }
        
        public override string GetDisplayName()
        {
            return $"Order #{Id} - {TotalAmount:C}";
        }
    }
    
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public string CustomerUsername { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        
        public override bool IsValid()
        {
            return ProductId > 0 && !string.IsNullOrEmpty(CustomerUsername) && Rating >= 1 && Rating <= 5;
        }
        
        public override string GetDisplayName()
        {
            return $"{Rating}/5 - {CustomerUsername}";
        }
    }
}
