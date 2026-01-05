#pragma once
#using <System.dll>
#using <System.Data.dll>

using namespace System;
using namespace System::Data;
using namespace System::Data::Odbc;

public ref class DatabaseConnection
{
private:
    static String^ connectionString = "DRIVER={MySQL ODBC 8.0 Unicode Driver};SERVER=localhost;DATABASE=greenlife;UID=root;PWD=root1234;";
    static OdbcConnection^ connection;

public:
    static bool Connect()
    {
        try
        {
            connection = gcnew OdbcConnection(connectionString);
            connection->Open();
            return true;
        }
        catch (Exception^ ex)
        {
            return false;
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