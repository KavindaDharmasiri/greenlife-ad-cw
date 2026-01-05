using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp1.Backend
{
    public static class ValidationHelper
    {
        // Email validation
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return emailRegex.IsMatch(email);
        }

        // Phone validation
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            var phoneRegex = new Regex(@"^\+?[\d\s\-\(\)]{10,15}$");
            return phoneRegex.IsMatch(phone);
        }

        // Price validation
        public static bool IsValidPrice(string priceText, out decimal price)
        {
            return decimal.TryParse(priceText, out price) && price > 0;
        }

        // Stock validation
        public static bool IsValidStock(string stockText, out int stock)
        {
            return int.TryParse(stockText, out stock) && stock >= 0;
        }

        // Rating validation
        public static bool IsValidRating(int rating)
        {
            return rating >= 1 && rating <= 5;
        }

        // Required field validation
        public static bool IsNotEmpty(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        // Password strength validation
        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6) return false;
            return Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$");
        }
    }

    public static class ExceptionHandler
    {
        public static void HandleException(Exception ex, string context = "")
        {
            string message = $"An error occurred";
            if (!string.IsNullOrEmpty(context))
                message += $" in {context}";
            
            message += $":\n\n{ex.Message}";

            if (ex.InnerException != null)
                message += $"\n\nInner Exception: {ex.InnerException.Message}";

            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            // Log to file (simple implementation)
            LogError(ex, context);
        }

        private static void LogError(Exception ex, string context)
        {
            try
            {
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}: {ex.Message}\n{ex.StackTrace}\n\n";
                System.IO.File.AppendAllText("error_log.txt", logEntry);
            }
            catch
            {
                // Ignore logging errors
            }
        }

        public static T SafeExecute<T>(Func<T> operation, T defaultValue = default(T), string context = "")
        {
            try
            {
                return operation();
            }
            catch (Exception ex)
            {
                HandleException(ex, context);
                return defaultValue;
            }
        }

        public static void SafeExecute(Action operation, string context = "")
        {
            try
            {
                operation();
            }
            catch (Exception ex)
            {
                HandleException(ex, context);
            }
        }
    }

    // Custom exceptions
    public class ProductNotFoundException : Exception
    {
        public ProductNotFoundException(int productId) : base($"Product with ID {productId} not found.") { }
    }

    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string productName, int available, int requested) 
            : base($"Insufficient stock for {productName}. Available: {available}, Requested: {requested}") { }
    }

    public class InvalidOrderException : Exception
    {
        public InvalidOrderException(string message) : base(message) { }
    }

    public class DatabaseConnectionException : Exception
    {
        public DatabaseConnectionException(string message) : base($"Database connection error: {message}") { }
    }
}