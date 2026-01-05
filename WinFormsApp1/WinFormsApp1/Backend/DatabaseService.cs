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
                    discount_percentage DECIMAL(5,2) DEFAULT 0,
                    stock INT DEFAULT 0,
                    supplier VARCHAR(100),
                    low_stock_threshold INT DEFAULT 10,
                    rating DECIMAL(3,2) DEFAULT 0,
                    review_count INT DEFAULT 0,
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
            
            // Run migrations for new columns
            RunMigrations(connection);
            
            // Add sample data if products table is empty
            AddSampleData(connection);
        }
        
        private static void RunMigrations(MySqlConnection connection)
        {
            try
            {
                // Check and add new columns manually
                AddColumnIfNotExists(connection, "products", "description", "TEXT");
                AddColumnIfNotExists(connection, "products", "image_url", "VARCHAR(255)");
                AddColumnIfNotExists(connection, "users", "last_login", "TIMESTAMP NULL");
                AddColumnIfNotExists(connection, "orders", "delivery_address", "TEXT");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Migration error: {ex.Message}");
            }
        }
        
        private static void AddColumnIfNotExists(MySqlConnection connection, string tableName, string columnName, string columnType)
        {
            try
            {
                // Check if column exists
                var checkQuery = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '{tableName}' AND COLUMN_NAME = '{columnName}'";
                using (var cmd = new MySqlCommand(checkQuery, connection))
                {
                    var exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    if (!exists)
                    {
                        var alterQuery = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnType}";
                        ExecuteNonQuery(connection, alterQuery);
                    }
                }
            }
            catch
            {
                // Ignore errors - column might already exist
            }
        }
        
        private static void AddSampleData(MySqlConnection connection)
        {
            try
            {
                // Check if products exist
                var checkQuery = "SELECT COUNT(*) FROM products";
                using (var cmd = new MySqlCommand(checkQuery, connection))
                {
                    var count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count == 0)
                    {
                        // Add sample products
                        var insertProducts = @"
                            INSERT INTO products (name, category, price, stock, supplier) VALUES
                            ('Laptop', 'Electronics', 999.99, 15, 'TechCorp'),
                            ('Mouse', 'Electronics', 25.99, 50, 'TechCorp'),
                            ('Keyboard', 'Electronics', 79.99, 30, 'TechCorp'),
                            ('Monitor', 'Electronics', 299.99, 20, 'DisplayTech'),
                            ('Headphones', 'Electronics', 149.99, 25, 'AudioMax')
                        ";
                        
                        using (var insertCmd = new MySqlCommand(insertProducts, connection))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail initialization
                System.Diagnostics.Debug.WriteLine($"Sample data error: {ex.Message}");
            }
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
                        cmd.Parameters.AddWithValue("@userType", user is Admin ? "Admin" : "Customer");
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
                        query = @"INSERT INTO products (name, category, price, discount_percentage, stock, supplier, low_stock_threshold, rating, review_count) 
                                 VALUES (@name, @category, @price, @discount, @stock, @supplier, @threshold, @rating, @reviewCount)";
                    }
                    else
                    {
                        query = @"UPDATE products SET name=@name, category=@category, price=@price, discount_percentage=@discount,
                                 stock=@stock, supplier=@supplier, rating=@rating, review_count=@reviewCount WHERE id=@id";
                    }
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", product.Name);
                        cmd.Parameters.AddWithValue("@category", product.Category);
                        cmd.Parameters.AddWithValue("@price", product.Price);
                        cmd.Parameters.AddWithValue("@discount", product.DiscountPercentage);
                        cmd.Parameters.AddWithValue("@stock", product.Stock);
                        cmd.Parameters.AddWithValue("@supplier", product.Supplier ?? "");
                        cmd.Parameters.AddWithValue("@rating", product.Rating);
                        cmd.Parameters.AddWithValue("@reviewCount", product.ReviewCount);
                        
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
                    System.Diagnostics.Debug.WriteLine($"Executing query: {query}");
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new Product
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Name = reader["name"].ToString(),
                                Category = reader["category"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                DiscountPercentage = HasColumn(reader, "discount_percentage") ? Convert.ToDecimal(reader["discount_percentage"]) : 0,
                                Stock = Convert.ToInt32(reader["stock"]),
                                Supplier = reader["supplier"].ToString(),
                                LowStockThreshold = HasColumn(reader, "low_stock_threshold") ? Convert.ToInt32(reader["low_stock_threshold"]) : 10,
                                Rating = HasColumn(reader, "rating") ? Convert.ToDecimal(reader["rating"]) : 0,
                                ReviewCount = HasColumn(reader, "review_count") ? Convert.ToInt32(reader["review_count"]) : 0
                            };
                            products.Add(product);
                            System.Diagnostics.Debug.WriteLine($"Loaded product: {product.Name}");
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine($"Total products loaded: {products.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllProducts error: {ex.Message}");
                throw;
            }
            return products;
        }
        
        private static bool HasColumn(IDataReader reader, string columnName)
        {
            try
            {
                return reader[columnName] != null;
            }
            catch
            {
                return false;
            }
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
                    
                    // First check if order exists
                    var checkQuery = "SELECT COUNT(*) FROM orders WHERE id = @id";
                    using (var checkCmd = new MySqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@id", orderId);
                        var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                        if (!exists)
                        {
                            return false;
                        }
                    }
                    
                    // Update the status
                    var query = "UPDATE orders SET status = @status WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@id", orderId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateOrderStatus error: {ex.Message}");
                return false;
            }
        }
        
        public static bool SaveOrder(Order order)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = @"INSERT INTO orders (customer_username, order_date, status, total_amount) 
                                 VALUES (@username, @date, @status, @amount)";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", order.CustomerUsername);
                        cmd.Parameters.AddWithValue("@date", order.OrderDate);
                        cmd.Parameters.AddWithValue("@status", order.Status);
                        cmd.Parameters.AddWithValue("@amount", order.TotalAmount);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        
        public static bool UpdateCustomer(Customer customer)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = @"UPDATE users SET email=@email, full_name=@fullName, address=@address, phone=@phone 
                                 WHERE username=@username AND user_type='Customer'";
                    
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@email", customer.Email ?? "");
                        cmd.Parameters.AddWithValue("@fullName", customer.FullName ?? "");
                        cmd.Parameters.AddWithValue("@address", customer.Address ?? "");
                        cmd.Parameters.AddWithValue("@phone", customer.Phone ?? "");
                        cmd.Parameters.AddWithValue("@username", customer.Username);
                        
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