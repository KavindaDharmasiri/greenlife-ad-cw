using System;
using System.Collections.Generic;

namespace WinFormsApp1.Backend
{
    // Abstract base class for all database operations
    public abstract class BaseRepository<T>
    {
        protected string connectionString = "Server=localhost;Database=greenlife;Uid=root;Pwd=root1234;";
        
        public abstract bool Save(T entity);
        public abstract T GetById(int id);
        public abstract List<T> GetAll();
        public abstract bool Delete(int id);
        
        // Common validation method
        protected virtual bool ValidateEntity(T entity)
        {
            return entity != null;
        }
    }
    
    // Interface for searchable entities
    public interface ISearchable<T>
    {
        List<T> Search(string keyword);
        List<T> FilterByCategory(string category);
    }
    
    // Interface for entities that can be rated
    public interface IRatable
    {
        decimal Rating { get; set; }
        int ReviewCount { get; set; }
        void AddRating(int rating);
    }
    
    // Interface for order processing
    public interface IOrderProcessor
    {
        bool ProcessOrder(Order order);
        bool UpdateOrderStatus(int orderId, string status);
        List<Order> GetOrdersByCustomer(string username);
    }
    
    // Abstract class for all business entities
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public abstract bool IsValid();
        public abstract string GetDisplayName();
    }
}