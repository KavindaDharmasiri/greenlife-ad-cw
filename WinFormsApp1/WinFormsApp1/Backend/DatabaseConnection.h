#pragma once
#using <System.dll>
#using <System.Data.dll>

using namespace System;
using namespace System::Data;
using namespace System::Data::Odbc;

public ref class DatabaseConnection
{
private:
    static String^ connectionString = "DRIVER={MySQL ODBC 8.0 Unicode Driver};SERVER=localhost;UID=root;PWD=root1234;";
    static String^ dbConnectionString = "DRIVER={MySQL ODBC 8.0 Unicode Driver};SERVER=localhost;DATABASE=greenlife;UID=root;PWD=root1234;";
    static OdbcConnection^ connection;

public:
    static bool Connect()
    {
        try
        {
            // First connect without database to create it
            connection = gcnew OdbcConnection(connectionString);
            connection->Open();
            
            // Create database if not exists
            OdbcCommand^ createDbCmd = gcnew OdbcCommand("CREATE DATABASE IF NOT EXISTS greenlife", connection);
            createDbCmd->ExecuteNonQuery();
            
            connection->Close();
            
            // Now connect to the specific database
            connection = gcnew OdbcConnection(dbConnectionString);
            connection->Open();
            
            // Create tables if not exist
            CreateTables();
            
            return true;
        }
        catch (Exception^ ex)
        {
            return false;
        }
    }
    
    static void CreateTables()
    {
        try
        {
            // Create Users table
            String^ createUsersTable = "CREATE TABLE IF NOT EXISTS users (" +
                "id INT AUTO_INCREMENT PRIMARY KEY," +
                "username VARCHAR(50) UNIQUE NOT NULL, " +
                "email VARCHAR(100), " +
                "password VARCHAR(255) NOT NULL, " +
                "user_type VARCHAR(20) NOT NULL, " +
                "full_name VARCHAR(100), " +
                "address TEXT, " +
                "phone VARCHAR(20), " +
                "admin_level VARCHAR(50), " +
                "created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP" +
                ")";
            
            OdbcCommand^ cmd1 = gcnew OdbcCommand(createUsersTable, connection);
            cmd1->ExecuteNonQuery();
            
            // Create Products table
            String^ createProductsTable = "CREATE TABLE IF NOT EXISTS products (" +
                "id INT AUTO_INCREMENT PRIMARY KEY, " +
                "name VARCHAR(100) NOT NULL, " +
                "category VARCHAR(50), " +
                "price DECIMAL(10,2) NOT NULL, " +
                "stock INT DEFAULT 0, " +
                "supplier VARCHAR(100), " +
                "low_stock_threshold INT DEFAULT 10, " +
                "created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP" +
                ")";
            
            OdbcCommand^ cmd2 = gcnew OdbcCommand(createProductsTable, connection);
            cmd2->ExecuteNonQuery();
            
            // Create Orders table
            String^ createOrdersTable = "CREATE TABLE IF NOT EXISTS orders (" +
                "id INT AUTO_INCREMENT PRIMARY KEY, " +
                "customer_username VARCHAR(50) NOT NULL, " +
                "order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP, " +
                "status VARCHAR(20) DEFAULT 'Pending', " +
                "total_amount DECIMAL(10,2) NOT NULL" +
                ")";
            
            OdbcCommand^ cmd3 = gcnew OdbcCommand(createOrdersTable, connection);
            cmd3->ExecuteNonQuery();
        }
        catch (Exception^ ex)
        {
            // Handle table creation errors
        }
    }

    static void Disconnect()
    {
        if (connection != nullptr && connection->State == ConnectionState::Open)
        {
            connection->Close();
        }
    }

    static OdbcConnection^ GetConnection()
    {
        return connection;
    }
};