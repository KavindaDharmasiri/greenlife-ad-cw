using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public static class DatabaseService
    {
        private static string connectionString = "Server=localhost;Database=greenlife;Uid=root;Pwd=root1234;";
        
        public static bool InitializeDatabase()
        {
            try
            {
                // First connect without database to create it
                var serverConnection = "Server=localhost;Uid=root;Pwd=root1234;";
                using (var connection = new MySqlConnection(serverConnection))
                {
                    connection.Open();
                    var createDbCmd = new MySqlCommand("CREATE DATABASE IF NOT EXISTS greenlife", connection);
                    createDbCmd.ExecuteNonQuery();
                }
                
                // Now create tables
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    CreateTables(connection);
                }
                
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Database initialization failed: {ex.Message}");
                return false;
            }
        }
        
        private static void CreateTables(MySqlConnection connection)
        {
            var createUsersTable = @"
                CREATE TABLE IF NOT EXISTS users (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    username VARCHAR(50) UNIQUE NOT NULL,
                    email VARCHAR(100),
                    password VARCHAR(255) NOT NULL,
                    user_type VARCHAR(20) NOT NULL,
                    full_name VARCHAR(100),
                    address TEXT,
                    phone VARCHAR(20),
                    admin_level VARCHAR(50),
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )";
            
            var createProductsTable = @"
                CREATE TABLE IF NOT EXISTS products (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    name VARCHAR(100) NOT NULL,
                    category VARCHAR(50),
                    price DECIMAL(10,2) NOT NULL,
                    stock INT DEFAULT 0,
                    supplier VARCHAR(100),
                    low_stock_threshold INT DEFAULT 10,
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )";
            
            var createOrdersTable = @"
                CREATE TABLE IF NOT EXISTS orders (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    customer_username VARCHAR(50) NOT NULL,
                    order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    status VARCHAR(20) DEFAULT 'Pending',
                    total_amount DECIMAL(10,2) NOT NULL
                )";
            
            ExecuteNonQuery(connection, createUsersTable);
            ExecuteNonQuery(connection, createProductsTable);
            ExecuteNonQuery(connection, createOrdersTable);
        }
        
        private static void ExecuteNonQuery(MySqlConnection connection, string query)
        {
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }
        
        // User operations
        public static bool SaveUser(User user)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = @"INSERT INTO users (username, email, password, user_type, full_name, address, phone, admin_level) 
                                 VALUES (@username, @email, @password, @userType, @fullName, @address, @phone, @adminLevel)";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@email", user.Email ?? "");
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@userType", user.UserType);
                        cmd.Parameters.AddWithValue("@fullName", user is Customer c ? c.FullName ?? "" : "");
                        cmd.Parameters.AddWithValue("@address", user is Customer c2 ? c2.Address ?? "" : "");
                        cmd.Parameters.AddWithValue("@phone", user is Customer c3 ? c3.Phone ?? "" : "");
                        cmd.Parameters.AddWithValue("@adminLevel", user is Admin a ? a.AdminLevel ?? "" : "");
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        
        public static User GetUser(string username, string password)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM users WHERE username = @username AND password = @password";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var userType = reader["user_type"].ToString();
                                if (userType == "Admin")
                                {
                                    return new Admin
                                    {
                                        Username = reader["username"].ToString(),
                                        Email = reader["email"].ToString(),
                                        Password = reader["password"].ToString(),
                                        AdminLevel = reader["admin_level"].ToString()
                                    };
                                }
                                else
                                {
                                    return new Customer
                                    {
                                        Username = reader["username"].ToString(),
                                        Email = reader["email"].ToString(),
                                        Password = reader["password"].ToString(),
                                        FullName = reader["full_name"].ToString(),
                                        Address = reader["address"].ToString(),
                                        Phone = reader["phone"].ToString()
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch { }
            return null;
        }
        
        public static List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM users WHERE user_type = 'Customer'";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add(new Customer
                            {
                                Username = reader["username"].ToString(),
                                Email = reader["email"].ToString(),
                                FullName = reader["full_name"].ToString(),
                                Address = reader["address"].ToString(),
                                Phone = reader["phone"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }
            return customers;
        }
        
        // Product operations
        public static bool SaveProduct(Product product)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query;
                    
                    if (product.Id == 0)
                    {
                        query = @"INSERT INTO products (name, category, price, stock, supplier, low_stock_threshold) 
                                 VALUES (@name, @category, @price, @stock, @supplier, @threshold)";
                    }
                    else
                    {
                        query = @"UPDATE products SET name=@name, category=@category, price=@price, 
                                 stock=@stock, supplier=@supplier WHERE id=@id";
                    }
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", product.Name);
                        cmd.Parameters.AddWithValue("@category", product.Category);
                        cmd.Parameters.AddWithValue("@price", product.Price);
                        cmd.Parameters.AddWithValue("@stock", product.Stock);
                        cmd.Parameters.AddWithValue("@supplier", product.Supplier ?? "");
                        
                        if (product.Id == 0)
                            cmd.Parameters.AddWithValue("@threshold", product.LowStockThreshold);
                        else
                            cmd.Parameters.AddWithValue("@id", product.Id);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        
        public static List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM products";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Name = reader["name"].ToString(),
                                Category = reader["category"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                Stock = Convert.ToInt32(reader["stock"]),
                                Supplier = reader["supplier"].ToString(),
                                LowStockThreshold = Convert.ToInt32(reader["low_stock_threshold"])
                            });
                        }
                    }
                }
            }
            catch { }
            return products;
        }
        
        public static bool DeleteProduct(int productId)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "DELETE FROM products WHERE id = @id";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        
        // Order operations
        public static List<Order> GetAllOrders()
        {
            var orders = new List<Order>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM orders";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                CustomerUsername = reader["customer_username"].ToString(),
                                OrderDate = Convert.ToDateTime(reader["order_date"]),
                                Status = reader["status"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["total_amount"])
                            });
                        }
                    }
                }
            }
            catch { }
            return orders;
        }
        
        public static bool UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "UPDATE orders SET status = @status WHERE id = @id";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@id", orderId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}