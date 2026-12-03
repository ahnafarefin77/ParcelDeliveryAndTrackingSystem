using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem.Database
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.MasterConn))
                {
                    con.Open();
                    string createDb = "IF DB_ID('ParcelTrackingDB') IS NULL CREATE DATABASE ParcelTrackingDB;";
                    using (SqlCommand cmd = new SqlCommand(createDb, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                string createTables = @"
                IF OBJECT_ID('Users', 'U') IS NULL
                CREATE TABLE Users (
                    UserId INT IDENTITY(1,1) PRIMARY KEY,
                    FullName NVARCHAR(100) NOT NULL,
                    Email NVARCHAR(100) UNIQUE NOT NULL,
                    Password NVARCHAR(100) NOT NULL,
                    Phone NVARCHAR(20) NOT NULL,
                    Address NVARCHAR(250),
                    Role NVARCHAR(20) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
                );

                IF OBJECT_ID('Parcels', 'U') IS NULL
                CREATE TABLE Parcels (
                    ParcelId INT IDENTITY(1,1) PRIMARY KEY,
                    TrackingNumber NVARCHAR(30) UNIQUE NOT NULL,
                    SenderId INT FOREIGN KEY REFERENCES Users(UserId),
                    RiderId INT NULL FOREIGN KEY REFERENCES Users(UserId),
                    ReceiverName NVARCHAR(100) NOT NULL,
                    ReceiverPhone NVARCHAR(20) NOT NULL,
                    ReceiverAddress NVARCHAR(250) NOT NULL,
                    WeightKg DECIMAL(5,2) NOT NULL,
                    DeliveryCharge DECIMAL(10,2) NOT NULL,
                    PaymentMethod NVARCHAR(30) NOT NULL,
                    CurrentStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
                    CreatedAt DATETIME DEFAULT GETDATE()
                );

                IF OBJECT_ID('TrackingLogs', 'U') IS NULL
                CREATE TABLE TrackingLogs (
                    LogId INT IDENTITY(1,1) PRIMARY KEY,
                    ParcelId INT FOREIGN KEY REFERENCES Parcels(ParcelId),
                    Status NVARCHAR(30) NOT NULL,
                    Note NVARCHAR(200),
                    UpdatedAt DATETIME DEFAULT GETDATE()
                );

                IF OBJECT_ID('Reviews', 'U') IS NULL
                CREATE TABLE Reviews (
                    ReviewId INT IDENTITY(1,1) PRIMARY KEY,
                    ParcelId INT UNIQUE FOREIGN KEY REFERENCES Parcels(ParcelId),
                    CustomerId INT FOREIGN KEY REFERENCES Users(UserId),
                    RiderId INT FOREIGN KEY REFERENCES Users(UserId),
                    Rating INT NOT NULL,
                    Comment NVARCHAR(300)
                );

                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@gmail.com')
                INSERT INTO Users (FullName, Email, Password, Phone, Address, Role, Status)
                VALUES 
                ('Super Admin', 'admin@gmail.com', '1234', '01700000001', 'Dhaka', 'Admin', 'Active'),
                ('Rahim Customer', 'customer@gmail.com', '1234', '01700000002', 'Bashundhara, Dhaka', 'Customer', 'Active'),
                ('Karim Rider', 'rider@gmail.com', '1234', '01700000003', 'Uttara, Dhaka', 'Rider', 'Active');";

                DbHelper.ExecuteQuery(createTables);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}
