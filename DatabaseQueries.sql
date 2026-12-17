IF DB_ID('ParcelAutoDB') IS NULL
    CREATE DATABASE ParcelAutoDB;
GO

USE ParcelAutoDB;
GO

IF OBJECT_ID('UserRoles', 'U') IS NULL
CREATE TABLE UserRoles (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(20) UNIQUE NOT NULL,
    AccessLevel NVARCHAR(100) NOT NULL
);

IF OBJECT_ID('Users', 'U') IS NULL
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL FOREIGN KEY REFERENCES UserRoles(RoleName),
    AccountStatus NVARCHAR(20) NOT NULL DEFAULT 'Active'
);

IF OBJECT_ID('CourierPartners', 'U') IS NULL
CREATE TABLE CourierPartners (
    CourierID INT PRIMARY KEY IDENTITY(1,1),
    CompanyName NVARCHAR(100) UNIQUE NOT NULL,
    ServiceArea NVARCHAR(50) NOT NULL DEFAULT 'Nationwide',
    BaseCharge DECIMAL(10,2) NOT NULL DEFAULT 60.00
);

IF OBJECT_ID('Parcels', 'U') IS NULL
CREATE TABLE Parcels (
    ParcelID INT PRIMARY KEY IDENTITY(1,1),
    TrackingID NVARCHAR(50) UNIQUE NOT NULL,
    CompanyName NVARCHAR(100) NOT NULL FOREIGN KEY REFERENCES CourierPartners(CompanyName),
    CustomerName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Bidding Open',
    BidAmount DECIMAL(10,2) DEFAULT 0,
    RiderName NVARCHAR(100) DEFAULT 'Not Assigned',
    PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'Cash on Delivery',
    ParcelWeight NVARCHAR(30) NOT NULL DEFAULT 'Under 1 kg',
    CreatedAt DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('RiderBids', 'U') IS NULL
CREATE TABLE RiderBids (
    BidID INT PRIMARY KEY IDENTITY(1,1),
    ParcelID INT NOT NULL FOREIGN KEY REFERENCES Parcels(ParcelID) ON DELETE CASCADE,
    RiderName NVARCHAR(100) NOT NULL,
    OfferedFee DECIMAL(10,2) NOT NULL,
    BidStatus NVARCHAR(30) NOT NULL DEFAULT 'Bid Placed',
    BidTime DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('DeliveryStatusLogs', 'U') IS NULL
CREATE TABLE DeliveryStatusLogs (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    TrackingID NVARCHAR(50) NOT NULL FOREIGN KEY REFERENCES Parcels(TrackingID) ON DELETE CASCADE,
    CurrentStatus NVARCHAR(50) NOT NULL,
    UpdatedBy NVARCHAR(100) NOT NULL,
    Remarks NVARCHAR(200),
    UpdatedAt DATETIME DEFAULT GETDATE()
);

IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleName = 'Admin')
    INSERT INTO UserRoles (RoleName, AccessLevel) VALUES ('Admin', 'Full System & Parcel Control');
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleName = 'Company')
    INSERT INTO UserRoles (RoleName, AccessLevel) VALUES ('Company', 'Merchant Bid Approval & Courier Management');
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleName = 'Rider')
    INSERT INTO UserRoles (RoleName, AccessLevel) VALUES ('Rider', 'Parcel Bidding & Delivery Status Execution');
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleName = 'Customer')
    INSERT INTO UserRoles (RoleName, AccessLevel) VALUES ('Customer', 'Parcel Booking & Live Tracking');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@gmail.com')
    INSERT INTO Users (FullName, Email, Password, Role, AccountStatus) VALUES ('System Admin', 'admin@gmail.com', '123', 'Admin', 'Active');
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'company@gmail.com')
    INSERT INTO Users (FullName, Email, Password, Role, AccountStatus) VALUES ('Merchant Portal', 'company@gmail.com', '123', 'Company', 'Active');
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'rider@gmail.com')
    INSERT INTO Users (FullName, Email, Password, Role, AccountStatus) VALUES ('Rider Portal', 'rider@gmail.com', '123', 'Rider', 'Active');
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'customer@gmail.com')
    INSERT INTO Users (FullName, Email, Password, Role, AccountStatus) VALUES ('Customer Portal', 'customer@gmail.com', '123', 'Customer', 'Active');

IF NOT EXISTS (SELECT 1 FROM CourierPartners WHERE CompanyName = 'Pathao Courier')
    INSERT INTO CourierPartners (CompanyName, ServiceArea, BaseCharge) VALUES 
    ('Pathao Courier', 'Nationwide', 60.00),
    ('Steadfast Courier', 'Nationwide', 60.00),
    ('RedX Delivery', 'Nationwide', 65.00),
    ('Sundarban Courier', 'Nationwide', 70.00),
    ('eCourier', 'Metro & Suburb', 60.00),
    ('Paperfly', 'Nationwide', 65.00);




SELECT FullName, Role FROM Users WHERE Email = @Email AND Password = @Password AND AccountStatus = 'Active';


INSERT INTO Users (FullName, Email, Password, Role) VALUES (@FullName, @Email, @Password, @Role);

SELECT COUNT(*) FROM Parcels WHERE TrackingID = @TrackingID;


INSERT INTO Parcels (TrackingID, CompanyName, CustomerName, Address, Status, PaymentMethod, ParcelWeight)
VALUES (@TrackingID, @CompanyName, @CustomerName, @Address, 'Bidding Open', @PaymentMethod, @ParcelWeight);
INSERT INTO DeliveryStatusLogs (TrackingID, CurrentStatus, UpdatedBy, Remarks) VALUES (@TrackingID, 'Bidding Open', @CustomerName, 'Parcel booked by customer');


SELECT CompanyName, Address, RiderName, BidAmount, Status FROM Parcels WHERE TrackingID = @TrackingID;


INSERT INTO RiderBids (ParcelID, RiderName, OfferedFee, BidStatus)
SELECT ParcelID, @RiderName, @BidAmount, 'Bid Placed' FROM Parcels WHERE ParcelID = @ParcelID AND Status IN ('Bidding Open', 'Bid Placed');
UPDATE Parcels SET BidAmount = @BidAmount, RiderName = @RiderName, Status = 'Bid Placed' WHERE ParcelID = @ParcelID AND Status IN ('Bidding Open', 'Bid Placed');


INSERT INTO DeliveryStatusLogs (TrackingID, CurrentStatus, UpdatedBy, Remarks)
SELECT TrackingID, 'Rider Assigned', 'Company', 'Rider bid accepted' FROM Parcels WHERE ParcelID = @ParcelID AND Status = 'Bid Placed';
UPDATE Parcels SET Status = 'Rider Assigned' WHERE ParcelID = @ParcelID AND Status = 'Bid Placed';
UPDATE RiderBids SET BidStatus = 'Accepted' WHERE ParcelID = @ParcelID AND RiderName = @RiderName AND BidStatus = 'Bid Placed';
UPDATE RiderBids SET BidStatus = 'Rejected' WHERE ParcelID = @ParcelID AND RiderName <> @RiderName AND BidStatus = 'Bid Placed';


INSERT INTO DeliveryStatusLogs (TrackingID, CurrentStatus, UpdatedBy, Remarks)
SELECT TrackingID, 'Bidding Open', 'Company', 'Rider bid rejected' FROM Parcels WHERE ParcelID = @ParcelID AND Status = 'Bid Placed';
UPDATE Parcels SET Status = 'Bidding Open', BidAmount = 0, RiderName = 'Not Assigned' WHERE ParcelID = @ParcelID AND Status = 'Bid Placed';
UPDATE RiderBids SET BidStatus = 'Rejected' WHERE ParcelID = @ParcelID AND BidStatus = 'Bid Placed';


INSERT INTO DeliveryStatusLogs (TrackingID, CurrentStatus, UpdatedBy, Remarks)
SELECT TrackingID, @Status, @RiderName, 'Status updated by assigned rider' FROM Parcels
WHERE ParcelID = @ParcelID AND RiderName = @RiderName AND Status NOT IN ('Bidding Open', 'Bid Placed', 'Delivered') AND Status <> @Status;
UPDATE Parcels SET Status = @Status WHERE ParcelID = @ParcelID AND RiderName = @RiderName AND Status NOT IN ('Bidding Open', 'Bid Placed', 'Delivered');


SELECT ParcelID, TrackingID, CompanyName, CustomerName, RiderName, BidAmount, Status FROM Parcels ORDER BY ParcelID DESC;
DELETE FROM Parcels WHERE ParcelID = @ParcelID;