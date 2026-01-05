using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public class StoreDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<OrderReview> OrderReviews { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;Database=greenlife;Uid=root;Pwd=root1234;", 
                ServerVersion.AutoDetect("Server=localhost;Database=greenlife;Uid=root;Pwd=root1234;"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Table Per Hierarchy (TPH) inheritance
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Admin>("Admin")
                .HasValue<Customer>("Customer");

            // Configure relationships
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed admin user with hashed password
            var hashedPassword = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("admin123")));
            modelBuilder.Entity<Admin>().HasData(
                new Admin { Id = 1, Username = "admin", Password = hashedPassword, Email = "admin@store.com", AdminLevel = "Super" }
            );

            // Seed sample products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Gaming Laptop", Category = "Electronics", Price = 1299.99m, Stock = 15, Supplier = "TechCorp" },
                new Product { Id = 2, Name = "Wireless Mouse", Category = "Electronics", Price = 29.99m, Stock = 50, Supplier = "TechCorp" },
                new Product { Id = 3, Name = "Mechanical Keyboard", Category = "Electronics", Price = 89.99m, Stock = 30, Supplier = "TechCorp" },
                new Product { Id = 4, Name = "4K Monitor", Category = "Electronics", Price = 399.99m, Stock = 20, Supplier = "DisplayTech" },
                new Product { Id = 5, Name = "Bluetooth Headphones", Category = "Electronics", Price = 159.99m, Stock = 25, Supplier = "AudioMax" }
            );
        }

        public void InitializeDatabase()
        {
            try
            {
                Database.EnsureCreated();  // Create database if it doesn't exist
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Database initialization failed: {ex.Message}", "Database Error");
            }
        }
    }
}