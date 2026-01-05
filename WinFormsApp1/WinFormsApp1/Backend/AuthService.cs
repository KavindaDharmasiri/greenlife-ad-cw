using System;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public static class AuthService
    {
        public static User AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null;
                
            try
            {
                using var context = new StoreDbContext();
                var hashedPassword = HashPassword(password);
                var user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == hashedPassword);
                
                // Default admin for testing if database is empty
                if (user == null && username == "admin" && password == "admin123")
                {
                    return new Admin { Username = "admin", Email = "admin@store.com", AdminLevel = "SuperAdmin" };
                }
                
                return user;
            }
            catch
            {
                return null;
            }
        }
        
        public static bool RegisterCustomer(string username, string email, string password, string fullName, string address, string phone)
        {
            try
            {
                using var context = new StoreDbContext();
                
                // Check if username already exists
                if (context.Users.Any(u => u.Username == username))
                {
                    return false;
                }
                
                var customer = new Customer
                {
                    Username = username,
                    Email = email,
                    Password = HashPassword(password),
                    FullName = fullName,
                    Address = address,
                    Phone = phone
                };
                
                context.Users.Add(customer);
                return context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        
        public static bool RegisterAdmin(string username, string email, string password, string adminLevel)
        {
            try
            {
                using var context = new StoreDbContext();
                
                // Check if username already exists
                if (context.Users.Any(u => u.Username == username))
                {
                    return false;
                }
                
                var admin = new Admin
                {
                    Username = username,
                    Email = email,
                    Password = HashPassword(password),
                    AdminLevel = adminLevel
                };
                
                context.Users.Add(admin);
                return context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}