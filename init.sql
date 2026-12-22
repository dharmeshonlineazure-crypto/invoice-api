-- Idempotent setup for a new or existing ShopBridgeDb database.
-- Safe to run more than once. Existing rows are left unchanged.

IF DB_ID(N'ShopBridgeDb') IS NULL
BEGIN
    CREATE DATABASE ShopBridgeDb;
END
GO

USE ShopBridgeDb;
GO

IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices (
        InvoiceID INT PRIMARY KEY,
        CustomerName VARCHAR(100)
    );
END
GO

IF OBJECT_ID(N'dbo.InvoiceItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoiceItems (
        ItemID INT PRIMARY KEY,
        InvoiceID INT,
        Name VARCHAR(100),
        Price DECIMAL(10,2),
        FOREIGN KEY (InvoiceID) REFERENCES dbo.Invoices(InvoiceID)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceID = 1)
    INSERT INTO dbo.Invoices (InvoiceID, CustomerName) VALUES (1, 'John Doe');

IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceID = 2)
    INSERT INTO dbo.Invoices (InvoiceID, CustomerName) VALUES (2, 'Jane Smith');

IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceID = 3)
    INSERT INTO dbo.Invoices (InvoiceID, CustomerName) VALUES (3, 'Acme Corp');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 1)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (1, 1, 'Widget A', 19.99);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 2)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (2, 1, 'Widget B', 9.50);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 3)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (3, 1, 'Widget C', 5.00);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 4)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (4, 2, 'Gadget A', 29.99);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 5)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (5, 2, 'Gadget B', 14.25);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 6)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (6, 3, 'Service Fee', 100.00);

IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ItemID = 7)
    INSERT INTO dbo.InvoiceItems (ItemID, InvoiceID, Name, Price) VALUES (7, 3, 'Support Plan', 49.00);
GO
