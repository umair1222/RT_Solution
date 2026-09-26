-- SQL Script to add BatchSize column to Products table
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE Name = N'BatchSize' AND Object_ID = Object_ID(N'Products')
)
BEGIN
    ALTER TABLE Products ADD BatchSize INT NULL;
    PRINT 'Added BatchSize column to Products table successfully.';
END
ELSE
BEGIN
    PRINT 'BatchSize column already exists in Products table.';
END
GO
