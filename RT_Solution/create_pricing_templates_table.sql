USE [RT_Solution_db];
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PricingTemplates')
BEGIN
    CREATE TABLE PricingTemplates (
        PricingTemplateId INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        VariantId INT NULL,
        CostPrice DECIMAL(18,2) NOT NULL,
        SellingPrice DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_PricingTemplates_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE,
        CONSTRAINT FK_PricingTemplates_Variants FOREIGN KEY (VariantId) REFERENCES ProductVariants(VariantId) ON DELETE NO ACTION
    );

    CREATE UNIQUE NONCLUSTERED INDEX UQ_PricingTemplates_ProductVariant
    ON PricingTemplates(ProductId, VariantId);

    PRINT 'PricingTemplates table and constraints created.';

    -- Seed base product prices
    INSERT INTO PricingTemplates (ProductId, VariantId, CostPrice, SellingPrice, CreatedAt, UpdatedAt)
    SELECT ProductId, NULL, CostPrice, SellingPrice, GETUTCDATE(), GETUTCDATE()
    FROM Products
    WHERE ProductId NOT IN (SELECT DISTINCT ProductId FROM PricingTemplates WHERE VariantId IS NULL);

    -- Seed variant prices
    INSERT INTO PricingTemplates (ProductId, VariantId, CostPrice, SellingPrice, CreatedAt, UpdatedAt)
    SELECT ProductId, VariantId, ISNULL(VariantCostPrice, 0), ISNULL(VariantSellingPrice, 0), GETUTCDATE(), GETUTCDATE()
    FROM ProductVariants
    WHERE VariantId NOT IN (SELECT DISTINCT VariantId FROM PricingTemplates WHERE VariantId IS NOT NULL);

    PRINT 'Existing product and variant prices seeded to PricingTemplates.';
END
ELSE
BEGIN
    PRINT 'PricingTemplates table already exists.';
END
GO
