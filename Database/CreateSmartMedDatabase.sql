-- SmartMed Pharmacy Database Setup
-- Server: MSI

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'SmartMedPharmacy')
BEGIN
    CREATE DATABASE SmartMedPharmacy;
END
GO

USE SmartMedPharmacy;
GO

-- Drop tables in dependency order (for re-run)
IF OBJECT_ID('dbo.CartItems', 'U') IS NOT NULL DROP TABLE dbo.CartItems;
IF OBJECT_ID('dbo.OrderDetails', 'U') IS NOT NULL DROP TABLE dbo.OrderDetails;
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Prescriptions', 'U') IS NOT NULL DROP TABLE dbo.Prescriptions;
IF OBJECT_ID('dbo.Promotions', 'U') IS NOT NULL DROP TABLE dbo.Promotions;
IF OBJECT_ID('dbo.MedicinePriceOptions', 'U') IS NOT NULL DROP TABLE dbo.MedicinePriceOptions;
IF OBJECT_ID('dbo.Medicines', 'U') IS NOT NULL DROP TABLE dbo.Medicines;
IF OBJECT_ID('dbo.AdminNotificationSettings', 'U') IS NOT NULL DROP TABLE dbo.AdminNotificationSettings;
IF OBJECT_ID('dbo.PharmacySettings', 'U') IS NOT NULL DROP TABLE dbo.PharmacySettings;
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID('dbo.Admins', 'U') IS NOT NULL DROP TABLE dbo.Admins;
GO

CREATE TABLE Admins (
    AdminID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
);

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    Password NVARCHAR(100) NOT NULL,
    ProfileImagePath NVARCHAR(500) NULL,
    MemberSince DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
);

CREATE TABLE Medicines (
    MedicineID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Dosage NVARCHAR(50) NULL,
    Supplier NVARCHAR(100) NULL,
    BuyType NVARCHAR(50) NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    MinimumStockLevel INT NOT NULL DEFAULT 30,
    IsAvailable BIT NOT NULL DEFAULT 1,
    ExpiryYear INT NULL,
    ExpiryDate DATE NULL
);

CREATE TABLE MedicinePriceOptions (
    PriceOptionID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT NOT NULL REFERENCES Medicines(MedicineID) ON DELETE CASCADE,
    OptionName NVARCHAR(50) NOT NULL,
    UnitDescription NVARCHAR(100) NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);

CREATE TABLE Promotions (
    PromotionID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT NOT NULL REFERENCES Medicines(MedicineID) ON DELETE CASCADE,
    DiscountPercentage DECIMAL(5,2) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL
);

CREATE TABLE Orders (
    OrderID INT IDENTITY(1001,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(50) NULL,
    SubTotal DECIMAL(10,2) NOT NULL,
    Discount DECIMAL(10,2) NOT NULL DEFAULT 0,
    FinalTotal DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Pending'
);

CREATE TABLE OrderDetails (
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL REFERENCES Orders(OrderID) ON DELETE CASCADE,
    MedicineName NVARCHAR(100) NOT NULL,
    BuyType NVARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);

CREATE TABLE Prescriptions (
    PrescriptionID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL REFERENCES Customers(CustomerID) ON DELETE CASCADE,
    ImagePath NVARCHAR(500) NULL,
    DoctorName NVARCHAR(100) NULL,
    Note NVARCHAR(500) NULL,
    RequiredMedicine NVARCHAR(100) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    UploadedDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE CartItems (
    CartItemID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Username NVARCHAR(50) NOT NULL,
    MedicineName NVARCHAR(100) NOT NULL,
    BuyType NVARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);

CREATE TABLE AdminNotificationSettings (
    AdminID INT PRIMARY KEY REFERENCES Admins(AdminID) ON DELETE CASCADE,
    LowStockAlert BIT NOT NULL DEFAULT 1,
    OrderNotification BIT NOT NULL DEFAULT 1,
    ExpiryAlert BIT NOT NULL DEFAULT 1
);

CREATE TABLE PharmacySettings (
    SettingID INT IDENTITY(1,1) PRIMARY KEY,
    PharmacyName NVARCHAR(100) NOT NULL,
    Contact NVARCHAR(50) NULL
);
GO

-- Seed Admins
SET IDENTITY_INSERT Admins ON;
INSERT INTO Admins (AdminID, Username, Name, Email, Phone, Password, Role, Status) VALUES
(1, 'admin', 'John Fernando', 'john.admin@smartmed.com', '0771234567', 'admin123', 'Admin', 'Active'),
(2, 'superadmin', 'Super Admin', 'super@smartmed.com', '0779876543', 'super123', 'Super Admin', 'Active'),
(3, 'sara', 'Sara Perera', 'sara.admin@smartmed.com', '0771112233', 'sara123', 'Admin', 'Active'),
(4, 'admin3', 'Kamala Silva', 'kamala@smartmed.com', '0772223344', 'admin3123', 'Admin', 'Active'),
(5, 'mike', 'Mike Silva', 'mike.admin@smartmed.com', '0773334455', 'mike123', 'Admin', 'Blocked');
SET IDENTITY_INSERT Admins OFF;

-- Seed Customers
INSERT INTO Customers (FullName, Username, Email, PhoneNumber, Address, Password, Status, MemberSince) VALUES
('John Fernando', 'customer', 'john@gmail.com', '0771234567', 'Colombo', 'customer123', 'Active', '2026-01-01'),
('Sara Perera', 'sara', 'sara@gmail.com', '0712345678', 'Kandy', 'sara123', 'Active', '2026-02-01'),
('Mike Silva', 'mike', 'mike@gmail.com', '0789876543', 'Galle', 'mike123', 'Blocked', '2025-11-01');

-- Seed Medicines
SET IDENTITY_INSERT Medicines ON;
INSERT INTO Medicines (MedicineID, Name, Category, Dosage, Supplier, BuyType, StockQuantity, MinimumStockLevel, IsAvailable, ExpiryYear, ExpiryDate) VALUES
(1, 'PANADOL', 'Pain Relief', '500mg', 'ABC Pharma', 'Strip', 20, 50, 1, 2027, '2027-12-31'),
(2, 'VITAMIN C', 'Vitamin', '1000mg', 'HealthPlus', 'Box', 100, 30, 1, 2027, '2027-10-15'),
(3, 'SYRUP', 'Syrup', '100ml', 'Wellness Pharma', 'Bottle', 5, 20, 1, 2028, '2028-03-20'),
(4, 'PARACETAMOL', 'Fever', '650mg', 'MediCare Labs', 'Strip', 60, 25, 1, 2028, '2028-06-30');
SET IDENTITY_INSERT Medicines OFF;

-- Seed Medicine Price Options
INSERT INTO MedicinePriceOptions (MedicineID, OptionName, UnitDescription, UnitPrice) VALUES
(1, 'Loose', '1 Tablet', 10.00),
(1, 'Strip', '10 Tablets', 100.00),
(2, 'Pack', '1 Pack', 500.00),
(3, 'Bottle', '1 Bottle', 250.00),
(4, 'Loose', '1 Tablet', 12.00),
(4, 'Strip', '10 Tablets', 110.00);

-- Seed Promotions
INSERT INTO Promotions (MedicineID, DiscountPercentage, StartDate, EndDate) VALUES
(1, 10.00, '2026-01-01', '2026-12-31'),
(2, 20.00, '2026-01-01', '2026-12-31');

-- Seed Pharmacy Settings
INSERT INTO PharmacySettings (PharmacyName, Contact) VALUES ('SmartMed Pharmacy', '0771234567');

-- Seed Admin Notification Settings
INSERT INTO AdminNotificationSettings (AdminID, LowStockAlert, OrderNotification, ExpiryAlert)
SELECT AdminID, 1, 1, 1 FROM Admins;

PRINT 'SmartMedPharmacy database created successfully on MSI.';
GO
