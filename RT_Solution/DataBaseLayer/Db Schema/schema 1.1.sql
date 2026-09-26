-- 1. Add CustomAttributes to Product
ALTER TABLE Products
ADD CustomAttributes NVARCHAR(MAX) NULL;
GO

-- 2. Add CustomAttributes to ProductVariant
ALTER TABLE ProductVariants
ADD CustomAttributes NVARCHAR(MAX) NULL;
GO

-- 3. Add BinLocation to Inventory
ALTER TABLE Inventory
ADD BinLocation NVARCHAR(255) NULL;
GO

-- 4. Create UnitOfMeasureConversion Table
CREATE TABLE UnitOfMeasureConversions (
    ConversionId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    FromUom NVARCHAR(50) NOT NULL,
    ToUom NVARCHAR(50) NOT NULL,
    ConversionFactor DECIMAL(18, 4) NOT NULL,
    
    CONSTRAINT FK_UnitOfMeasureConversion_Product FOREIGN KEY (ProductId)
        REFERENCES Products(ProductId)
);
GO
