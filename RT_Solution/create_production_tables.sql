-- SQL Script to add ProductType column and create BillOfMaterials and ProductionEntries tables

-- 1. Add ProductType column to Products
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE Name = N'ProductType' AND Object_ID = Object_ID(N'Products')
)
BEGIN
    ALTER TABLE Products ADD ProductType NVARCHAR(50) NOT NULL DEFAULT 'Standard';
    PRINT 'Added ProductType column to Products table successfully.';
END
ELSE
BEGIN
    PRINT 'ProductType column already exists in Products table.';
END
GO

-- 2. Create BillOfMaterials table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BillOfMaterials]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[BillOfMaterials] (
        [BOMId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ParentProductId] INT NOT NULL,
        [ComponentProductId] INT NOT NULL,
        [Quantity] DECIMAL(18,4) NOT NULL,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_BOM_ParentProduct] FOREIGN KEY ([ParentProductId]) REFERENCES [dbo].[Products]([ProductId]) ON DELETE CASCADE,
        CONSTRAINT [FK_BOM_ComponentProduct] FOREIGN KEY ([ComponentProductId]) REFERENCES [dbo].[Products]([ProductId]) ON DELETE NO ACTION
    );
    PRINT 'Created BillOfMaterials table successfully.';
END
ELSE
BEGIN
    PRINT 'BillOfMaterials table already exists.';
END
GO

-- 3. Create ProductionEntries table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductionEntries]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ProductionEntries] (
        [ProductionId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductionNumber] NVARCHAR(50) NOT NULL,
        [ProductId] INT NOT NULL,
        [LocationId] INT NOT NULL,
        [Quantity] DECIMAL(18,4) NOT NULL,
        [BatchId] INT NULL,
        [ProductionDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [Notes] NVARCHAR(500) NULL,
        [CreatedBy] INT NOT NULL,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_Production_Product] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
        CONSTRAINT [FK_Production_Location] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations]([LocationId]),
        CONSTRAINT [FK_Production_Batch] FOREIGN KEY ([BatchId]) REFERENCES [dbo].[ProductBatches]([BatchId]) ON DELETE SET NULL,
        CONSTRAINT [FK_Production_User] FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([UserId])
    );
    PRINT 'Created ProductionEntries table successfully.';
END
ELSE
BEGIN
    PRINT 'ProductionEntries table already exists.';
END
GO
