using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WinFormsApp1.Backend
{
    // Abstract base class showing inheritance
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public abstract bool IsValid();
        public abstract string GetDisplayName();
    }
    
    // Interface showing polymorphism
    public interface IRatable
    {
        decimal Rating { get; set; }
        int ReviewCount { get; set; }
        void AddRating(int rating);
    }
    
    // Abstract User class showing inheritance
    public abstract class User : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Email { get; set; }
        
        [Required, MaxLength(255)]
        public string Password { get; set; } = string.Empty;
        
        public override bool IsValid()
        {
            return !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password);
        }
    }
    
    // Admin class inheriting from User
    public class Admin : User
    {
        [MaxLength(50)]
        public string? AdminLevel { get; set; }
        
        public override string GetDisplayName()
        {
            return $"Admin: {Username}";
        }
    }
    
    // Customer class inheriting from User
    public class Customer : User
    {
        [MaxLength(100)]
        public string? FullName { get; set; }
        
        public string? Address { get; set; }
        
        [MaxLength(20)]
        public string? Phone { get; set; }
        
        public override string GetDisplayName()
        {
            return $"Customer: {FullName ?? Username}";
        }
    }
    
    // Product class implementing interface
    [Table("Products")]
    public class Product : BaseEntity, IRatable
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? Category { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; } = 0;
        
        public decimal DiscountedPrice => Price - (Price * DiscountPercentage / 100);
        
        public int Stock { get; set; }
        
        [MaxLength(100)]
        public string? Supplier { get; set; }
        
        public int LowStockThreshold { get; set; } = 10;
        
        [Column(TypeName = "decimal(3,2)")]
        public decimal Rating { get; set; } = 0;
        
        public int ReviewCount { get; set; } = 0;
        
        public override bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && Price > 0 && Stock >= 0;
        }
        
        public override string GetDisplayName()
        {
            return DiscountPercentage > 0 ? 
                $"{Name} - {Price:C} ({DiscountPercentage}% OFF = {DiscountedPrice:C})" : 
                $"{Name} - {Price:C}";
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
    
    // Order class with composition
    [Table("Orders")]
    public class Order : BaseEntity
    {
        [Required, MaxLength(50)]
        public string CustomerUsername { get; set; } = string.Empty;
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }
        
        // Navigation property showing composition
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        
        public override bool IsValid()
        {
            return !string.IsNullOrEmpty(CustomerUsername) && TotalAmount > 0 && Items.Any();
        }
        
        public override string GetDisplayName()
        {
            return $"Order #{Id} - {TotalAmount:C}";
        }
    }
    
    // OrderItem class showing composition
    [Table("OrderItems")]
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        
        [MaxLength(100)]
        public string? ProductName { get; set; }
        
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        
        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        
        public override bool IsValid()
        {
            return ProductId > 0 && Quantity > 0 && Price > 0;
        }
        
        public override string GetDisplayName()
        {
            return $"{ProductName} x{Quantity}";
        }
    }
    
    // Review class showing aggregation
    [Table("Reviews")]
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        
        [Required, MaxLength(50)]
        public string CustomerUsername { get; set; } = string.Empty;
        
        public int Rating { get; set; }
        
        public string? Comment { get; set; }
        
        public DateTime ReviewDate { get; set; } = DateTime.Now;
        
        // Navigation property
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        
        public override bool IsValid()
        {
            return ProductId > 0 && !string.IsNullOrEmpty(CustomerUsername) && Rating >= 1 && Rating <= 5;
        }
        
        public override string GetDisplayName()
        {
            return $"{Rating}/5 - {CustomerUsername}";
        }
    }
    
    // Order Review class for rating completed orders
    [Table("OrderReviews")]
    public class OrderReview : BaseEntity
    {
        public int OrderId { get; set; }
        
        [Required, MaxLength(50)]
        public string CustomerUsername { get; set; } = string.Empty;
        
        public int Rating { get; set; }
        
        public string? Message { get; set; }
        
        public DateTime ReviewDate { get; set; } = DateTime.Now;
        
        // Navigation property
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
        
        public override bool IsValid()
        {
            return OrderId > 0 && !string.IsNullOrEmpty(CustomerUsername) && Rating >= 1 && Rating <= 5;
        }
        
        public override string GetDisplayName()
        {
            return $"Order #{OrderId} - {Rating}/5 stars";
        }
    }
}
