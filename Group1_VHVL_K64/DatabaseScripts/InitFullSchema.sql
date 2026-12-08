-- =============================================================================
-- Script khởi tạo toàn bộ schema CSDL HoangHoanFurniture (SQL Server)
-- Chạy trên database trống khi triển khai mới (idempotent - chạy lại an toàn).
-- Lưu ý: Nếu bạn đã có dữ liệu sản phẩm/danh mục ở máy local, nên xuất
-- Schema + Data từ SSMS (Tasks -> Generate Scripts -> Schema and data)
-- để giữ nguyên toàn bộ sản phẩm, danh mục và tài khoản hiện có.
-- =============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Admin')
BEGIN
    CREATE TABLE dbo.[Admin] (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Fullname NVARCHAR(150) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        PlainPassword VARCHAR(255) NOT NULL CONSTRAINT DF_Admin_PlainPassword DEFAULT (''),
        PasswordHash VARCHAR(255) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Categories')
BEGIN
    CREATE TABLE dbo.Categories (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Customers')
BEGIN
    CREATE TABLE dbo.Customers (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Fullname NVARCHAR(150) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        PlainPassword VARCHAR(255) NOT NULL CONSTRAINT DF_Customers_PlainPassword DEFAULT (''),
        PasswordHash VARCHAR(255) NULL,
        Phone VARCHAR(20) NULL,
        ShippingAddress NVARCHAR(500) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'CustomerInquiries')
BEGIN
    CREATE TABLE dbo.CustomerInquiries (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        Phone VARCHAR(20) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME NULL CONSTRAINT DF_CustomerInquiries_CreatedAt DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Partners')
BEGIN
    CREATE TABLE dbo.Partners (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        LogoURL NVARCHAR(500) NULL,
        WebsiteURL NVARCHAR(500) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Products')
BEGIN
    CREATE TABLE dbo.Products (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(250) NOT NULL,
        Details NVARCHAR(MAX) NULL,
        RateByStars DECIMAL(3,2) NULL CONSTRAINT DF_Products_RateByStars DEFAULT (0),
        Price DECIMAL(18,2) NOT NULL,
        NewPrice DECIMAL(18,2) NULL,
        URLImage NVARCHAR(500) NULL,
        CategoryID INT NULL,
        CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(ID)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Orders')
BEGIN
    CREATE TABLE dbo.Orders (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderNumber INT NOT NULL,
        CustomerID INT NOT NULL,
        OrderDate DATETIME NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (GETDATE()),
        Status NVARCHAR(50) NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (N'Pending'),
        TotalAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Orders_TotalAmount DEFAULT (0),
        ShippingAddress NVARCHAR(500) NULL,
        Phone NVARCHAR(20) NULL,
        Note NVARCHAR(1000) NULL,
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(ID),
        CONSTRAINT UX_Orders_OrderNumber UNIQUE (OrderNumber)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'OrderDetails')
BEGIN
    CREATE TABLE dbo.OrderDetails (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderID INT NOT NULL,
        ProductID INT NOT NULL,
        ProductName NVARCHAR(250) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        LineTotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(ID) ON DELETE CASCADE,
        CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ID)
    );
END
GO
