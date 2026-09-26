-- ============================================================
-- Bill of Materials (BOM) Database Script
-- Database: RT_Solution_db
-- Covers: BillOfMaterials table + ProductionEntries table
--         (both are part of the Manufacturing/Production module)
-- ============================================================


-- ─────────────────────────────────────────────────────────────
-- 1. BillOfMaterials Table
--    Defines the component structure of a finished/assembled product.
--    ParentProduct  → the finished product being manufactured
--    ComponentProduct → a raw material / sub-component used
-- ─────────────────────────────────────────────────────────────

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'BillOfMaterials'
)
BEGIN
    CREATE TABLE BillOfMaterials (
        BOMId              INT IDENTITY(1,1)   NOT NULL,
        ParentProductId    INT                 NOT NULL,   -- FK → Products (finished product)
        ComponentProductId INT                 NOT NULL,   -- FK → Products (raw material / sub-part)
        Quantity           DECIMAL(18,4)       NOT NULL,   -- qty of component needed per 1 parent unit
        CreatedAt          DATETIME            NOT NULL CONSTRAINT DF_BOM_CreatedAt DEFAULT GETUTCDATE(),
        UpdatedAt          DATETIME            NOT NULL CONSTRAINT DF_BOM_UpdatedAt DEFAULT GETUTCDATE(),

        -- Primary Key
        CONSTRAINT PK__BillOfMa__CA12FC9B72E8394F PRIMARY KEY (BOMId),

        -- Foreign Keys
        CONSTRAINT FK_BOM_ParentProduct
            FOREIGN KEY (ParentProductId)
            REFERENCES Products (ProductId),

        CONSTRAINT FK_BOM_ComponentProduct
            FOREIGN KEY (ComponentProductId)
            REFERENCES Products (ProductId)
            ON DELETE NO ACTION,

        -- Prevent a product being its own component
        CONSTRAINT CK_BOM_NoSelfReference
            CHECK (ParentProductId <> ComponentProductId),

        -- Prevent duplicate component entries for same parent
        CONSTRAINT UQ_BOM_ParentComponent
            UNIQUE (ParentProductId, ComponentProductId)
    );

    PRINT 'BillOfMaterials table created.';
END
ELSE
BEGIN
    PRINT 'BillOfMaterials table already exists.';
END
GO


-- ─────────────────────────────────────────────────────────────
-- 2. ProductionEntries Table
--    Records each production run — which product was manufactured,
--    in what quantity, at which location, and by which user.
-- ─────────────────────────────────────────────────────────────

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ProductionEntries'
)
BEGIN
    CREATE TABLE ProductionEntries (
        ProductionId     INT IDENTITY(1,1)   NOT NULL,
        ProductionNumber NVARCHAR(50)        NOT NULL,   -- unique production order number
        ProductId        INT                 NOT NULL,   -- FK → Products (finished product)
        LocationId       INT                 NOT NULL,   -- FK → Locations
        Quantity         DECIMAL(18,4)       NOT NULL,   -- quantity produced
        BatchId          INT                 NULL,       -- FK → ProductBatches (optional)
        ProductionDate   DATETIME            NOT NULL CONSTRAINT DF_PE_ProductionDate DEFAULT GETUTCDATE(),
        Notes            NVARCHAR(500)       NULL,
        CreatedBy        INT                 NOT NULL,   -- FK → Users
        CreatedAt        DATETIME            NOT NULL CONSTRAINT DF_PE_CreatedAt DEFAULT GETUTCDATE(),

        -- Primary Key
        CONSTRAINT PK__Producti__D5D9A2D5911F75D9 PRIMARY KEY (ProductionId),

        -- Unique production number
        CONSTRAINT UQ_ProductionEntries_Number UNIQUE (ProductionNumber),

        -- Foreign Keys
        CONSTRAINT FK_Production_Product
            FOREIGN KEY (ProductId)
            REFERENCES Products (ProductId)
            ON DELETE NO ACTION,

        CONSTRAINT FK_Production_Location
            FOREIGN KEY (LocationId)
            REFERENCES Locations (LocationId)
            ON DELETE NO ACTION,

        CONSTRAINT FK_Production_Batch
            FOREIGN KEY (BatchId)
            REFERENCES ProductBatches (BatchId)
            ON DELETE SET NULL,

        CONSTRAINT FK_Production_User
            FOREIGN KEY (CreatedBy)
            REFERENCES Users (UserId)
            ON DELETE NO ACTION
    );

    PRINT 'ProductionEntries table created.';
END
ELSE
BEGIN
    PRINT 'ProductionEntries table already exists.';
END
GO


-- ─────────────────────────────────────────────────────────────
-- 3. Useful Indexes
-- ─────────────────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BOM_ParentProductId')
    CREATE INDEX IX_BOM_ParentProductId ON BillOfMaterials (ParentProductId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BOM_ComponentProductId')
    CREATE INDEX IX_BOM_ComponentProductId ON BillOfMaterials (ComponentProductId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PE_ProductId')
    CREATE INDEX IX_PE_ProductId ON ProductionEntries (ProductId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PE_ProductionDate')
    CREATE INDEX IX_PE_ProductionDate ON ProductionEntries (ProductionDate);
GO


-- ─────────────────────────────────────────────────────────────
-- 4. Sample Data  (safe to run — uses existing product IDs)
--    Assumes at least 3 products exist in the Products table.
-- ─────────────────────────────────────────────────────────────

/*
-- Get first 3 product IDs to use in demo data
DECLARE @P1 INT, @P2 INT, @P3 INT;
SELECT TOP 1 @P1 = ProductId FROM Products WHERE IsActive = 1 ORDER BY ProductId ASC;
SELECT TOP 1 @P2 = ProductId FROM Products WHERE IsActive = 1 AND ProductId > @P1 ORDER BY ProductId ASC;
SELECT TOP 1 @P3 = ProductId FROM Products WHERE IsActive = 1 AND ProductId > @P2 ORDER BY ProductId ASC;

-- BOM: P1 is assembled from P2 (qty 2) and P3 (qty 1)
IF @P1 IS NOT NULL AND @P2 IS NOT NULL
BEGIN
    INSERT INTO BillOfMaterials (ParentProductId, ComponentProductId, Quantity)
    VALUES
        (@P1, @P2, 2.0000),
        (@P1, @P3, 1.0000);
    PRINT 'Sample BOM rows inserted.';
END

-- Production Entry: produced 10 units of P1 at Location 1
DECLARE @LocId INT;
SELECT TOP 1 @LocId = LocationId FROM Locations WHERE IsActive = 1 ORDER BY LocationId;

DECLARE @UserId INT;
SELECT TOP 1 @UserId = UserId FROM Users ORDER BY UserId;

IF @P1 IS NOT NULL AND @LocId IS NOT NULL AND @UserId IS NOT NULL
BEGIN
    INSERT INTO ProductionEntries (ProductionNumber, ProductId, LocationId, Quantity, ProductionDate, Notes, CreatedBy)
    VALUES ('PRD-000001', @P1, @LocId, 10.0000, GETUTCDATE(), 'Sample production run', @UserId);
    PRINT 'Sample ProductionEntry inserted.';
END
*/
GO


-- ─────────────────────────────────────────────────────────────
-- 5. Verification Queries
-- ─────────────────────────────────────────────────────────────

-- Check table structures
SELECT
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.IS_NULLABLE,
    c.COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS c
WHERE c.TABLE_NAME = 'BillOfMaterials'
ORDER BY c.ORDINAL_POSITION;
GO

SELECT
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.IS_NULLABLE,
    c.COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS c
WHERE c.TABLE_NAME = 'ProductionEntries'
ORDER BY c.ORDINAL_POSITION;
GO

-- BOM with product names (readable view)
SELECT
    b.BOMId,
    pp.ProductName   AS ParentProduct,
    cp.ProductName   AS ComponentProduct,
    b.Quantity,
    b.CreatedAt
FROM BillOfMaterials b
JOIN Products pp ON pp.ProductId = b.ParentProductId
JOIN Products cp ON cp.ProductId = b.ComponentProductId
ORDER BY pp.ProductName, cp.ProductName;
GO

-- Production entries with product and location names
SELECT
    pe.ProductionId,
    pe.ProductionNumber,
    p.ProductName,
    l.LocationName,
    pe.Quantity,
    pe.ProductionDate,
    pe.Notes,
    u.Username AS CreatedBy,
    pe.CreatedAt
FROM ProductionEntries pe
JOIN Products   p ON p.ProductId   = pe.ProductId
JOIN Locations  l ON l.LocationId  = pe.LocationId
JOIN Users      u ON u.UserId      = pe.CreatedBy
ORDER BY pe.ProductionDate DESC;
GO
