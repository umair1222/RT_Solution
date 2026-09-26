
-- 3. Update Sales Header

-- 4. Update Sales Details
-- Change Quantity to Decimal to support fractional units
-- Rename existing Discount to DiscountAmount and add new fields
EXEC sp_rename 'SalesOrderDetails.Discount', 'DiscountAmount', 'COLUMN';
ALTER TABLE SalesOrderDetails ADD DiscountPercentage DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;
ALTER TABLE SalesOrderDetails ADD TaxAmount DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;
ALTER TABLE SalesOrderDetails ADD TaxPercentage DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;


-- 6. Update Purchase Details
-- Change Quantities to Decimal
ALTER TABLE PurchaseOrderDetails ALTER COLUMN QuantityReceived DECIMAL(18, 2) NOT NULL;
-- Add Tax/Discount tracking
ALTER TABLE PurchaseOrderDetails ADD DiscountAmount DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;
ALTER TABLE PurchaseOrderDetails ADD DiscountPercentage DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;
ALTER TABLE PurchaseOrderDetails ADD TaxAmount DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;
ALTER TABLE PurchaseOrderDetails ADD TaxPercentage DECIMAL(18, 2) DEFAULT 0.00 NOT NULL;

-- 7. Update Inventory Tracking
-- Ensure all stock levels support decimal precision for accurate counting
ALTER TABLE Inventory ALTER COLUMN TotalQuantity DECIMAL(18, 2) NOT NULL;
ALTER TABLE Inventory ALTER COLUMN AvailableQuantity DECIMAL(18, 2) NOT NULL;
ALTER TABLE Inventory ALTER COLUMN ReservedQuantity DECIMAL(18, 2) NOT NULL;
ALTER TABLE Inventory ALTER COLUMN DamagedQuantity DECIMAL(18, 2) NOT NULL;




-- Rename and add Tax/Discount fields
EXEC sp_rename 'SalesOrderDetails.Discount', 'DiscountAmount', 'COLUMN';
-- 5. Update PurchaseOrderDetail Table
-- Change Quantities to Decimal
ALTER TABLE PurchaseOrderDetails ALTER COLUMN QuantityReceived DECIMAL(18, 2) NOT NULL;
-- Add Tax/Discount fields
-- 6. Update Inventory Table
-- Change all quantities to Decimal for precision
ALTER TABLE Inventory ALTER COLUMN TotalQuantity DECIMAL(18, 2) NOT NULL;
ALTER TABLE Inventory ALTER COLUMN AvailableQuantity DECIMAL(18, 2) NOT NULL;
ALTER TABLE Inventory ALTER COLUMN ReservedQuantity DECIMAL
