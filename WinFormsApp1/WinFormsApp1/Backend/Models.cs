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
    
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Supplier { get; set; }
        public int LowStockThreshold { get; set; } = 10;
    }
    
    public class Order
    {
        public int Id { get; set; }
        public string CustomerUsername { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
    }
    
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
