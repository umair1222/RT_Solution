-- Retail Management System - Database Schema
-- Execute this in SQL Server

USE [master]
GO

-- Drop existing database if needed
IF EXISTS(SELECT * FROM sys.databases WHERE name='RT_Solution_db')
BEGIN
    ALTER DATABASE RT_Solution_db SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RT_Solution_db;
END
GO

CREATE DATABASE RT_Solution_db
GO

USE RT_Solution_db
GO

-- ==================== MASTER DATA TABLES ====================

-- System Users Table
CREATE TABLE [dbo].[Users] (
    [UserId] INT PRIMARY KEY IDENTITY(1,1),
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [PhoneNumber] NVARCHAR(20),
    [Role] NVARCHAR(50) NOT NULL, -- Admin, Manager, Cashier, Staff, HR, Accountant
    [Department] NVARCHAR(100), -- HR, Finance, Sales, Operations
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Branch/Store Locations
CREATE TABLE [dbo].[Locations] (
    [LocationId] INT PRIMARY KEY IDENTITY(1,1),
    [LocationCode] NVARCHAR(50) NOT NULL UNIQUE,
    [LocationName] NVARCHAR(255) NOT NULL,
    [LocationType] NVARCHAR(50) NOT NULL, -- HeadOffice, Store, Warehouse, Distribution
    [ParentLocationId] INT, -- For hierarchy
    [Address] NVARCHAR(MAX) NOT NULL,
    [City] NVARCHAR(100),
    [State] NVARCHAR(50),
    [PostalCode] NVARCHAR(20),
    [Country] NVARCHAR(100),
    [ManagerId] INT,
    [PhoneNumber] NVARCHAR(20),
    [Email] NVARCHAR(255),
    [Latitude] DECIMAL(10, 8),
    [Longitude] DECIMAL(11, 8),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ParentLocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Users]([UserId])
);

-- Product Categories
CREATE TABLE [dbo].[Categories] (
    [CategoryId] INT PRIMARY KEY IDENTITY(1,1),
    [CategoryCode] NVARCHAR(50) NOT NULL UNIQUE,
    [CategoryName] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX),
    [ParentCategoryId] INT,
    [DisplayOrder] INT DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ParentCategoryId]) REFERENCES [dbo].[Categories]([CategoryId])
);

-- Products/Items
CREATE TABLE [dbo].[Products] (
    [ProductId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductCode] NVARCHAR(50) NOT NULL UNIQUE,
    [ProductName] NVARCHAR(255) NOT NULL,
    [SKU] NVARCHAR(100) NOT NULL UNIQUE,
    [Barcode] NVARCHAR(100),
    [CategoryId] INT NOT NULL,
    [Description] NVARCHAR(MAX),
    [ImageUrl] NVARCHAR(MAX),
    [UnitOfMeasure] NVARCHAR(20), -- Piece, KG, Liter, Box
    [CostPrice] DECIMAL(15, 2) NOT NULL,
    [SellingPrice] DECIMAL(15, 2) NOT NULL,
    [MinMargin] DECIMAL(5, 2), -- Minimum margin percentage
    [MaxDiscount] DECIMAL(5, 2), -- Maximum discount percentage
    [ReorderLevel] INT NOT NULL DEFAULT 10,
    [ReorderQuantity] INT,
    [TrackBatches] BIT NOT NULL DEFAULT 1,
    [IsPerishable] BIT NOT NULL DEFAULT 0,
    [ShelfLife] INT, -- Days
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([CategoryId]),
    INDEX IX_Products_SKU UNIQUE ([SKU]),
    INDEX IX_Products_Barcode ([Barcode]),
    INDEX IX_Products_CategoryId ([CategoryId])
);

-- Product Variants
CREATE TABLE [dbo].[ProductVariants] (
    [VariantId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [VariantName] NVARCHAR(255) NOT NULL,
    [VariantSKU] NVARCHAR(100) NOT NULL UNIQUE,
    [VariantBarcode] NVARCHAR(100),
    [Size] NVARCHAR(50),
    [Color] NVARCHAR(50),
    [Weight] DECIMAL(10, 2),
    [VariantCostPrice] DECIMAL(15, 2),
    [VariantSellingPrice] DECIMAL(15, 2),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]) ON DELETE CASCADE,
    INDEX IX_ProductVariants_ProductId ([ProductId])
);

-- ==================== BATCH & INVENTORY ====================

-- Product Batches (Stock tracking with batch details)
CREATE TABLE [dbo].[ProductBatches] (
    [BatchId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [BatchNumber] NVARCHAR(100) NOT NULL,
    [SerialNumber] NVARCHAR(100),
    [ManufacturingDate] DATETIME2,
    [ExpiryDate] DATETIME2,
    [ReceivingDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [SupplierLotNumber] NVARCHAR(100),
    [CostPriceAtBatch] DECIMAL(15, 2) NOT NULL,
    [TotalQuantityReceived] INT NOT NULL,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Expired, Discontinued, Recall
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    UNIQUE ([ProductId], [BatchNumber]),
    INDEX IX_ProductBatches_ExpiryDate ([ExpiryDate]),
    INDEX IX_ProductBatches_Status ([Status])
);

-- Inventory by Location and Batch
CREATE TABLE [dbo].[BatchInventory] (
    [BatchInventoryId] INT PRIMARY KEY IDENTITY(1,1),
    [BatchId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [AvailableQuantity] INT NOT NULL DEFAULT 0,
    [ReservedQuantity] INT NOT NULL DEFAULT 0,
    [DamagedQuantity] INT NOT NULL DEFAULT 0,
    [LastStockCheck] DATETIME2,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]) ON DELETE CASCADE,
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    UNIQUE ([BatchId], [LocationId]),
    INDEX IX_BatchInventory_LocationId ([LocationId])
);

-- Overall Inventory by Product and Location
CREATE TABLE [dbo].[Inventory] (
    [InventoryId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [TotalQuantity] INT NOT NULL DEFAULT 0,
    [AvailableQuantity] INT NOT NULL DEFAULT 0,
    [ReservedQuantity] INT NOT NULL DEFAULT 0,
    [DamagedQuantity] INT NOT NULL DEFAULT 0,
    [LastStockCheck] DATETIME2,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    UNIQUE ([ProductId], [LocationId]),
    INDEX IX_Inventory_ProductId ([ProductId]),
    INDEX IX_Inventory_LocationId ([LocationId])
);

-- Stock Movements Log
CREATE TABLE [dbo].[StockMovements] (
    [MovementId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [LocationId] INT NOT NULL,
    [MovementType] NVARCHAR(50) NOT NULL, -- In, Out, Transfer, Adjustment, QC_Reject, Damage
    [Quantity] INT NOT NULL,
    [ReferenceNumber] NVARCHAR(100), -- PO/SO number
    [Notes] NVARCHAR(MAX),
    [CreatedBy] INT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_StockMovements_CreatedAt ([CreatedAt]),
    INDEX IX_StockMovements_ProductId_LocationId ([ProductId], [LocationId])
);

-- Cycle Counts
CREATE TABLE [dbo].[CycleCounts] (
    [CycleCountId] INT PRIMARY KEY IDENTITY(1,1),
    [LocationId] INT NOT NULL,
    [CycleCountNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [CountDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [StartedBy] INT NOT NULL,
    [CompletedBy] INT,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'In Progress', -- In Progress, Completed, Reconciled
    [CountedAt] DATETIME2,
    [ReconciliedAt] DATETIME2,
    [Notes] NVARCHAR(MAX),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([StartedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([CompletedBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Cycle Count Details
CREATE TABLE [dbo].[CycleCountDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [CycleCountId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [SystemQuantity] INT,
    [CountedQuantity] INT,
    [Variance] INT,
    [Notes] NVARCHAR(MAX),
    FOREIGN KEY ([CycleCountId]) REFERENCES [dbo].[CycleCounts]([CycleCountId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- ==================== SUPPLIERS & PROCUREMENT ====================

-- Suppliers
CREATE TABLE [dbo].[Suppliers] (
    [SupplierId] INT PRIMARY KEY IDENTITY(1,1),
    [SupplierCode] NVARCHAR(50) NOT NULL UNIQUE,
    [SupplierName] NVARCHAR(255) NOT NULL,
    [ContactPerson] NVARCHAR(255),
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [Address] NVARCHAR(MAX),
    [City] NVARCHAR(100),
    [State] NVARCHAR(50),
    [PostalCode] NVARCHAR(20),
    [Country] NVARCHAR(100),
    [PaymentTerms] NVARCHAR(100),
    [TaxId] NVARCHAR(50),
    [Rating] DECIMAL(3, 2), -- 1-5
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    INDEX IX_Suppliers_SupplierCode ([SupplierCode])
);

-- Purchase Orders
CREATE TABLE [dbo].[PurchaseOrders] (
    [PurchaseOrderId] INT PRIMARY KEY IDENTITY(1,1),
    [PONumber] NVARCHAR(50) NOT NULL UNIQUE,
    [SupplierId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [OrderDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ExpectedDelivery] DATETIME2,
    [ActualDelivery] DATETIME2,
    [POStatus] NVARCHAR(50) NOT NULL DEFAULT 'Draft', -- Draft, Submitted, Received, Cancelled, Completed
    [TotalAmount] DECIMAL(15, 2) NOT NULL,
    [TaxAmount] DECIMAL(15, 2) DEFAULT 0,
    [FreightCost] DECIMAL(15, 2) DEFAULT 0,
    [CreatedBy] INT NOT NULL,
    [ApprovedBy] INT,
    [ApprovedAt] DATETIME2,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([SupplierId]) REFERENCES [dbo].[Suppliers]([SupplierId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ApprovedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_PurchaseOrders_PONumber ([PONumber]),
    INDEX IX_PurchaseOrders_OrderDate ([OrderDate])
);

-- Purchase Order Details
CREATE TABLE [dbo].[PurchaseOrderDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [PurchaseOrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [QuantityOrdered] INT NOT NULL,
    [QuantityReceived] INT NOT NULL DEFAULT 0,
    [UnitPrice] DECIMAL(15, 2) NOT NULL,
    [LineTotal] DECIMAL(15, 2) NOT NULL,
    [BatchNumber] NVARCHAR(100),
    [ManufacturingDate] DATETIME2,
    [ExpiryDate] DATETIME2,
    FOREIGN KEY ([PurchaseOrderId]) REFERENCES [dbo].[PurchaseOrders]([PurchaseOrderId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId])
);

-- Goods Receipt Note (GRN)
CREATE TABLE [dbo].[GoodsReceiptNotes] (
    [GrnId] INT PRIMARY KEY IDENTITY(1,1),
    [GrnNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [PurchaseOrderId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [ReceiptDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ReceivedBy] INT NOT NULL,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Partial, Complete, Verified
    [VerifiedBy] INT,
    [VerifiedAt] DATETIME2,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([PurchaseOrderId]) REFERENCES [dbo].[PurchaseOrders]([PurchaseOrderId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([ReceivedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([VerifiedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_GoodsReceiptNotes_GrnNumber ([GrnNumber])
);

-- GRN Details
CREATE TABLE [dbo].[GrnDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [GrnId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [OrderedQuantity] INT,
    [ReceivedQuantity] INT NOT NULL,
    [RejectedQuantity] INT DEFAULT 0,
    [UnitPrice] DECIMAL(15, 2),
    [RejectionReason] NVARCHAR(MAX),
    FOREIGN KEY ([GrnId]) REFERENCES [dbo].[GoodsReceiptNotes]([GrnId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- ==================== CUSTOMERS & CRM ====================

-- Customers
CREATE TABLE [dbo].[Customers] (
    [CustomerId] INT PRIMARY KEY IDENTITY(1,1),
    [CustomerCode] NVARCHAR(50) NOT NULL UNIQUE,
    [CustomerName] NVARCHAR(255) NOT NULL,
    [CustomerType] NVARCHAR(50) NOT NULL DEFAULT 'Retail', -- Retail, Wholesale, Corporate, Walk-in
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [AlternatePhone] NVARCHAR(20),
    [Address] NVARCHAR(MAX),
    [City] NVARCHAR(100),
    [State] NVARCHAR(50),
    [PostalCode] NVARCHAR(20),
    [Country] NVARCHAR(100),
    [TaxId] NVARCHAR(50),
    [CreditLimit] DECIMAL(15, 2) DEFAULT 0,
    [LoyaltyPoints] DECIMAL(15, 2) NOT NULL DEFAULT 0,
    [LoyaltyTier] NVARCHAR(50) NOT NULL DEFAULT 'Bronze', -- Bronze, Silver, Gold, Platinum
    [TotalPurchases] DECIMAL(15, 2) NOT NULL DEFAULT 0,
    [DateOfBirth] DATE,
    [Gender] NVARCHAR(10),
    [PreferredLanguage] NVARCHAR(50),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    INDEX IX_Customers_CustomerCode ([CustomerCode]),
    INDEX IX_Customers_CustomerName ([CustomerName])
);

-- Customer Addresses
CREATE TABLE [dbo].[CustomerAddresses] (
    [AddressId] INT PRIMARY KEY IDENTITY(1,1),
    [CustomerId] INT NOT NULL,
    [AddressType] NVARCHAR(50), -- Billing, Shipping, Work
    [AddressLine1] NVARCHAR(255),
    [AddressLine2] NVARCHAR(255),
    [City] NVARCHAR(100),
    [State] NVARCHAR(50),
    [PostalCode] NVARCHAR(20),
    [Country] NVARCHAR(100),
    [IsDefault] BIT DEFAULT 0,
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]) ON DELETE CASCADE
);

-- ==================== SALES & TRANSACTIONS ====================

-- Sales Quotations
CREATE TABLE [dbo].[Quotations] (
    [QuotationId] INT PRIMARY KEY IDENTITY(1,1),
    [QuotationNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [CustomerId] INT,
    [LocationId] INT NOT NULL,
    [QuotationDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ValidUntil] DATETIME2,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Draft', -- Draft, Sent, Accepted, Rejected, Expired
    [TotalAmount] DECIMAL(15, 2) NOT NULL,
    [CreatedBy] INT NOT NULL,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Quotation Details
CREATE TABLE [dbo].[QuotationDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [QuotationId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(15, 2) NOT NULL,
    [Discount] DECIMAL(15, 2) DEFAULT 0,
    [LineTotal] DECIMAL(15, 2) NOT NULL,
    FOREIGN KEY ([QuotationId]) REFERENCES [dbo].[Quotations]([QuotationId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId])
);

-- Sales Orders
CREATE TABLE [dbo].[SalesOrders] (
    [OrderId] INT PRIMARY KEY IDENTITY(1,1),
    [OrderNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [QuotationId] INT,
    [CustomerId] INT,
    [LocationId] INT NOT NULL,
    [OrderDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [DeliveryDate] DATETIME2,
    [ActualDeliveryDate] DATETIME2,
    [OrderStatus] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Confirmed, Shipped, Delivered, Cancelled
    [TotalAmount] DECIMAL(15, 2) NOT NULL,
    [DiscountAmount] DECIMAL(15, 2) NOT NULL DEFAULT 0,
    [TaxAmount] DECIMAL(15, 2) NOT NULL DEFAULT 0,
    [ShippingCost] DECIMAL(15, 2) DEFAULT 0,
    [FinalAmount] DECIMAL(15, 2) NOT NULL,
    [PaymentMethod] NVARCHAR(50), -- Cash, Card, Check, Online, Credit
    [PaymentStatus] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Partial, Completed, Failed
    [CashierId] INT NOT NULL,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([QuotationId]) REFERENCES [dbo].[Quotations]([QuotationId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CashierId]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_SalesOrders_OrderNumber ([OrderNumber]),
    INDEX IX_SalesOrders_OrderDate ([OrderDate])
);

-- Sales Order Details
CREATE TABLE [dbo].[SalesOrderDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(15, 2) NOT NULL,
    [Discount] DECIMAL(15, 2) DEFAULT 0,
    [LineTotal] DECIMAL(15, 2) NOT NULL,
    FOREIGN KEY ([OrderId]) REFERENCES [dbo].[SalesOrders]([OrderId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- POS Transactions
CREATE TABLE [dbo].[POSTransactions] (
    [TransactionId] INT PRIMARY KEY IDENTITY(1,1),
    [TransactionNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [LocationId] INT NOT NULL,
    [CustomerId] INT,
    [TransactionDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [TransactionType] NVARCHAR(50) NOT NULL, -- Sale, Refund
    [SubTotal] DECIMAL(15, 2) NOT NULL,
    [TaxAmount] DECIMAL(15, 2) DEFAULT 0,
    [DiscountAmount] DECIMAL(15, 2) DEFAULT 0,
    [FinalAmount] DECIMAL(15, 2) NOT NULL,
    [PaymentMethod] NVARCHAR(50) NOT NULL, -- Cash, Card, Mobile
    [CashierId] INT NOT NULL,
    [TerminalId] NVARCHAR(50),
    [ReceiptNumber] NVARCHAR(50),
    [Notes] NVARCHAR(MAX),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([CashierId]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_POSTransactions_TransactionDate ([TransactionDate])
);

-- POS Transaction Details
CREATE TABLE [dbo].[POSTransactionDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [TransactionId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(15, 2) NOT NULL,
    [Discount] DECIMAL(15, 2) DEFAULT 0,
    [LineTotal] DECIMAL(15, 2) NOT NULL,
    FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[POSTransactions]([TransactionId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- Returns & Refunds
CREATE TABLE [dbo].[Returns] (
    [ReturnId] INT PRIMARY KEY IDENTITY(1,1),
    [ReturnNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [OrderId] INT,
    [TransactionId] INT,
    [LocationId] INT NOT NULL,
    [CustomerId] INT,
    [ReturnDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ReturnStatus] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Rejected, Completed
    [ReturnReason] NVARCHAR(MAX),
    [RefundAmount] DECIMAL(15, 2),
    [RefundMethod] NVARCHAR(50), -- Cash, Card, Store Credit
    [ProcessedBy] INT NOT NULL,
    [ApprovedBy] INT,
    [ApprovedAt] DATETIME2,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([OrderId]) REFERENCES [dbo].[SalesOrders]([OrderId]),
    FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[POSTransactions]([TransactionId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([ProcessedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ApprovedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_Returns_ReturnNumber ([ReturnNumber])
);

-- Return Details
CREATE TABLE [dbo].[ReturnDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [ReturnId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [Quantity] INT NOT NULL,
    [RefundPrice] DECIMAL(15, 2) NOT NULL,
    [Reason] NVARCHAR(255),
    FOREIGN KEY ([ReturnId]) REFERENCES [dbo].[Returns]([ReturnId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- Invoices
CREATE TABLE [dbo].[Invoices] (
    [InvoiceId] INT PRIMARY KEY IDENTITY(1,1),
    [InvoiceNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [OrderId] INT,
    [TransactionId] INT,
    [CustomerId] INT,
    [LocationId] INT NOT NULL,
    [InvoiceDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [DueDate] DATETIME2,
    [SubTotal] DECIMAL(15, 2) NOT NULL,
    [TaxAmount] DECIMAL(15, 2),
    [DiscountAmount] DECIMAL(15, 2) DEFAULT 0,
    [TotalAmount] DECIMAL(15, 2) NOT NULL,
    [AmountPaid] DECIMAL(15, 2) DEFAULT 0,
    [BalanceDue] DECIMAL(15, 2),
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Draft', -- Draft, Sent, Viewed, Paid, Overdue, Cancelled
    [CreatedBy] INT NOT NULL,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([OrderId]) REFERENCES [dbo].[SalesOrders]([OrderId]),
    FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[POSTransactions]([TransactionId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_Invoices_InvoiceNumber ([InvoiceNumber])
);

-- ==================== FINANCIAL MANAGEMENT ====================

-- Payments Received
CREATE TABLE [dbo].[Payments] (
    [PaymentId] INT PRIMARY KEY IDENTITY(1,1),
    [PaymentNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [InvoiceId] INT,
    [CustomerId] INT,
    [PaymentDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [PaymentMethod] NVARCHAR(50) NOT NULL, -- Cash, Check, Card, Online, Bank Transfer
    [Amount] DECIMAL(15, 2) NOT NULL,
    [ReferenceNumber] NVARCHAR(100),
    [Notes] NVARCHAR(MAX),
    [RecordedBy] INT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([InvoiceId]) REFERENCES [dbo].[Invoices]([InvoiceId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([RecordedBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Chart of Accounts (Ledger)
CREATE TABLE [dbo].[ChartOfAccounts] (
    [AccountId] INT PRIMARY KEY IDENTITY(1,1),
    [AccountCode] NVARCHAR(50) NOT NULL UNIQUE,
    [AccountName] NVARCHAR(255) NOT NULL,
    [AccountType] NVARCHAR(50) NOT NULL, -- Asset, Liability, Equity, Revenue, Expense
    [SubAccountType] NVARCHAR(100), -- For categorization
    [OpeningBalance] DECIMAL(15, 2) DEFAULT 0,
    [CurrentBalance] DECIMAL(15, 2) DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- General Ledger
CREATE TABLE [dbo].[GeneralLedger] (
    [LedgerId] INT PRIMARY KEY IDENTITY(1,1),
    [AccountId] INT NOT NULL,
    [TransactionDate] DATETIME2 NOT NULL,
    [TransactionType] NVARCHAR(50), -- Invoice, Payment, Journal, Purchase, Refund
    [ReferenceNumber] NVARCHAR(100),
    [Debit] DECIMAL(15, 2) DEFAULT 0,
    [Credit] DECIMAL(15, 2) DEFAULT 0,
    [Description] NVARCHAR(MAX),
    [CreatedBy] INT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([AccountId]) REFERENCES [dbo].[ChartOfAccounts]([AccountId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_GeneralLedger_TransactionDate ([TransactionDate])
);

-- ==================== HR & PAYROLL ====================

-- Employee Master
CREATE TABLE [dbo].[Employees] (
    [EmployeeId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeCode] NVARCHAR(50) NOT NULL UNIQUE,
    [UserId] INT,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [DateOfBirth] DATE,
    [Gender] NVARCHAR(10),
    [Address] NVARCHAR(MAX),
    [City] NVARCHAR(100),
    [State] NVARCHAR(50),
    [PostalCode] NVARCHAR(20),
    [JoiningDate] DATE NOT NULL,
    [Department] NVARCHAR(100) NOT NULL,
    [Designation] NVARCHAR(100),
    [ReportingTo] INT,
    [LocationId] INT,
    [BasicSalary] DECIMAL(15, 2),
    [ImageUrl] NVARCHAR(500) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ReportingTo]) REFERENCES [dbo].[Employees]([EmployeeId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    INDEX IX_Employees_EmployeeCode ([EmployeeCode])
);

-- Attendance
CREATE TABLE [dbo].[Attendance] (
    [AttendanceId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [AttendanceDate] DATE NOT NULL,
    [CheckInTime] DATETIME2,
    [CheckOutTime] DATETIME2,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Absent', -- Present, Absent, Leave, Late, Half Day
    [WorkingHours] DECIMAL(5, 2),
    [LocationId] INT,
    [Notes] NVARCHAR(MAX),
    FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([EmployeeId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    UNIQUE ([EmployeeId], [AttendanceDate])
);

-- Employee Shifts
CREATE TABLE [dbo].[EmployeeShifts] (
    [ShiftId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [ShiftDate] DATE NOT NULL,
    [StartTime] TIME NOT NULL,
    [EndTime] TIME NOT NULL,
    [LocationId] INT NOT NULL,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Scheduled', -- Scheduled, CheckedIn, CheckedOut, Cancelled
    [CheckInTime] DATETIME2,
    [CheckOutTime] DATETIME2,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([EmployeeId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId])
);

-- Payroll
CREATE TABLE [dbo].[Payroll] (
    [PayrollId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [PayrollMonth] DATE NOT NULL,
    [BasicSalary] DECIMAL(15, 2),
    [HRA] DECIMAL(15, 2) DEFAULT 0,
    [Allowances] DECIMAL(15, 2) DEFAULT 0,
    [Deductions] DECIMAL(15, 2) DEFAULT 0,
    [TaxDeduction] DECIMAL(15, 2) DEFAULT 0,
    [GrossSalary] DECIMAL(15, 2),
    [NetSalary] DECIMAL(15, 2),
    [PaymentStatus] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Paid, Cancelled
    [PaymentDate] DATETIME2,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([EmployeeId]),
    UNIQUE ([EmployeeId], [PayrollMonth])
);

-- ==================== PROMOTIONS & LOYALTY ====================

-- Promotions/Discounts
CREATE TABLE [dbo].[Promotions] (
    [PromotionId] INT PRIMARY KEY IDENTITY(1,1),
    [PromotionCode] NVARCHAR(50) NOT NULL UNIQUE,
    [PromotionName] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX),
    [DiscountType] NVARCHAR(50) NOT NULL, -- Percentage, Fixed, Buy X Get Y, Volume
    [DiscountValue] DECIMAL(15, 2) NOT NULL,
    [StartDate] DATETIME2 NOT NULL,
    [EndDate] DATETIME2 NOT NULL,
    [MinimumPurchase] DECIMAL(15, 2),
    [MaxDiscount] DECIMAL(15, 2),
    [MaxUses] INT,
    [CurrentUses] INT DEFAULT 0,
    [ApplicableLocations] NVARCHAR(MAX), -- JSON array or comma-separated
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    INDEX IX_Promotions_PromotionCode ([PromotionCode])
);

-- Loyalty Program
CREATE TABLE [dbo].[LoyaltyProgram] (
    [ProgramId] INT PRIMARY KEY IDENTITY(1,1),
    [ProgramName] NVARCHAR(255) NOT NULL,
    [Tier] NVARCHAR(50) NOT NULL, -- Bronze, Silver, Gold, Platinum
    [MinPoints] INT,
    [MaxPoints] INT,
    [PointsPerRupee] DECIMAL(5, 2),
    [RewardValue] DECIMAL(15, 2),
    [Benefits] NVARCHAR(MAX),
    [IsActive] BIT NOT NULL DEFAULT 1
);

-- Customer Loyalty Points
CREATE TABLE [dbo].[LoyaltyPoints] (
    [PointsId] INT PRIMARY KEY IDENTITY(1,1),
    [CustomerId] INT NOT NULL,
    [TransactionId] INT,
    [OrderId] INT,
    [PointsEarned] DECIMAL(15, 2),
    [PointsRedeemed] DECIMAL(15, 2) DEFAULT 0,
    [TransactionType] NVARCHAR(50), -- Earned, Redeemed, Expired, Adjusted
    [ReferenceNumber] NVARCHAR(100),
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId]),
    FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[POSTransactions]([TransactionId]),
    FOREIGN KEY ([OrderId]) REFERENCES [dbo].[SalesOrders]([OrderId])
);

-- ==================== BATCH QUALITY & ALERTS ====================

-- Batch Quality Control
CREATE TABLE [dbo].[BatchQualityControl] (
    [QCId] INT PRIMARY KEY IDENTITY(1,1),
    [BatchId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [InspectionDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [QuantityInspected] INT NOT NULL,
    [QuantityAccepted] INT NOT NULL,
    [QuantityRejected] INT NOT NULL,
    [RejectionReason] NVARCHAR(MAX),
    [InspectedBy] INT NOT NULL,
    [Status] NVARCHAR(50) NOT NULL, -- Passed, Failed, PartiallyPassed
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([InspectedBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Batch Transfer Logs
CREATE TABLE [dbo].[BatchTransferLogs] (
    [TransferId] INT PRIMARY KEY IDENTITY(1,1),
    [BatchId] INT NOT NULL,
    [FromLocationId] INT NOT NULL,
    [ToLocationId] INT NOT NULL,
    [QuantityTransferred] INT NOT NULL,
    [TransferReason] NVARCHAR(100),
    [TransferDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [TransferredBy] INT NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]),
    FOREIGN KEY ([FromLocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([ToLocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([TransferredBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Batch Expiry Alerts
CREATE TABLE [dbo].[BatchExpiryAlerts] (
    [AlertId] INT PRIMARY KEY IDENTITY(1,1),
    [BatchId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [AlertType] NVARCHAR(50) NOT NULL, -- Warning (30 days), Critical (7 days), Expired
    [CurrentQuantity] INT NOT NULL,
    [AlertDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [IsResolved] BIT NOT NULL DEFAULT 0,
    [ResolvedAction] NVARCHAR(255), -- Sold, Destroyed, Donated, Recalled
    [ResolvedDate] DATETIME2,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]),
    FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    INDEX IX_BatchExpiryAlerts_IsResolved ([IsResolved])
);

-- Batch Allocations (for FIFO)
CREATE TABLE [dbo].[BatchAllocations] (
    [AllocationId] INT PRIMARY KEY IDENTITY(1,1),
    [SalesOrderDetailId] INT NOT NULL,
    [BatchId] INT NOT NULL,
    [AllocatedQuantity] INT NOT NULL,
    [FulfilledQuantity] INT NOT NULL DEFAULT 0,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Allocated', -- Allocated, Fulfilled, Cancelled
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([SalesOrderDetailId]) REFERENCES [dbo].[SalesOrderDetails]([DetailId]) ON DELETE CASCADE,
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- ==================== INTER-STORE TRANSFERS ====================

-- Stock Transfers
CREATE TABLE [dbo].[StockTransfers] (
    [TransferId] INT PRIMARY KEY IDENTITY(1,1),
    [TransferNumber] NVARCHAR(50) NOT NULL UNIQUE,
    [FromLocationId] INT NOT NULL,
    [ToLocationId] INT NOT NULL,
    [TransferDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [ExpectedDelivery] DATETIME2,
    [ActualDelivery] DATETIME2,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Shipped, Delivered, Received
    [InitiatedBy] INT NOT NULL,
    [ApprovedBy] INT,
    [ReceivedBy] INT,
    [TotalCost] DECIMAL(15, 2),
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([FromLocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([ToLocationId]) REFERENCES [dbo].[Locations]([LocationId]),
    FOREIGN KEY ([InitiatedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ApprovedBy]) REFERENCES [dbo].[Users]([UserId]),
    FOREIGN KEY ([ReceivedBy]) REFERENCES [dbo].[Users]([UserId])
);

-- Stock Transfer Details
CREATE TABLE [dbo].[StockTransferDetails] (
    [DetailId] INT PRIMARY KEY IDENTITY(1,1),
    [TransferId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [BatchId] INT,
    [QuantitySent] INT NOT NULL,
    [QuantityReceived] INT,
    [UnitCost] DECIMAL(15, 2),
    FOREIGN KEY ([TransferId]) REFERENCES [dbo].[StockTransfers]([TransferId]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId])
);

-- ==================== AUDIT & SYSTEM ====================

-- Audit Logs
CREATE TABLE [dbo].[AuditLogs] (
    [LogId] INT PRIMARY KEY IDENTITY(1,1),
    [UserId] INT NOT NULL,
    [Action] NVARCHAR(255) NOT NULL,
    [TableName] NVARCHAR(255),
    [RecordId] INT,
    [OldValue] NVARCHAR(MAX),
    [NewValue] NVARCHAR(MAX),
    [IPAddress] NVARCHAR(50),
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId]),
    INDEX IX_AuditLogs_CreatedAt ([CreatedAt]),
    INDEX IX_AuditLogs_TableName ([TableName])
);

-- System Settings
CREATE TABLE [dbo].[SystemSettings] (
    [SettingId] INT PRIMARY KEY IDENTITY(1,1),
    [SettingKey] NVARCHAR(100) NOT NULL UNIQUE,
    [SettingValue] NVARCHAR(MAX),
    [SettingType] NVARCHAR(50), -- String, Integer, Boolean, Decimal
    [Description] NVARCHAR(MAX),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

GO

-- Create Indexes for Performance
CREATE INDEX IX_Products_IsActive ON [dbo].[Products]([IsActive]);
CREATE INDEX IX_Customers_IsActive ON [dbo].[Customers]([IsActive]);
CREATE INDEX IX_Locations_IsActive ON [dbo].[Locations]([IsActive]);
CREATE INDEX IX_Suppliers_IsActive ON [dbo].[Suppliers]([IsActive]);
CREATE INDEX IX_SalesOrders_Status ON [dbo].[SalesOrders]([OrderStatus]);
CREATE INDEX IX_PurchaseOrders_Status ON [dbo].[PurchaseOrders]([POStatus]);
CREATE INDEX IX_Inventory_LocationId_ProductId ON [dbo].[Inventory]([LocationId], [ProductId]);
CREATE INDEX IX_StockMovements_LocationId ON [dbo].[StockMovements]([LocationId]);

GO

PRINT 'Database created successfully!'
GO