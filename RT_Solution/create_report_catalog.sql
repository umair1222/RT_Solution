-- ============================================================
-- Create ReportCatalog table and seed all system reports
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ReportCatalog')
BEGIN
    CREATE TABLE ReportCatalog (
        ReportId        INT IDENTITY(1,1) PRIMARY KEY,
        ReportName      NVARCHAR(120)   NOT NULL,
        Description     NVARCHAR(300)   NOT NULL,
        Category        NVARCHAR(80)    NOT NULL,   -- e.g. 'Accounts', 'Inventory', 'Sales & Purchase'
        Icon            NVARCHAR(80)    NOT NULL,   -- Font Awesome class
        ControllerName  NVARCHAR(100)   NOT NULL,
        ActionName      NVARCHAR(100)   NOT NULL DEFAULT 'Index',
        FilterType      NVARCHAR(60)    NOT NULL DEFAULT 'Date Range',  -- badge label
        DisplayOrder    INT             NOT NULL DEFAULT 0,
        IsActive        BIT             NOT NULL DEFAULT 1,
        CreatedAt       DATETIME        NOT NULL DEFAULT GETDATE()
    );
    PRINT 'ReportCatalog table created.';
END
ELSE
BEGIN
    PRINT 'ReportCatalog table already exists.';
END
GO

-- ─── Seed: Accounts ───────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM ReportCatalog WHERE Category = 'Accounts')
BEGIN
    INSERT INTO ReportCatalog (ReportName, Description, Category, Icon, ControllerName, ActionName, FilterType, DisplayOrder)
    VALUES
    ('Trial Balance',     'All account debit & credit balances for a selected period.',          'Accounts', 'fas fa-balance-scale',       'AccountReports', 'Index', 'Date Range', 10),
    ('Account Ledger',    'Transaction-level ledger for any chart of account.',                  'Accounts', 'fas fa-book-open',            'AccountReports', 'Index', 'Per Account', 20),
    ('Profit & Loss',     'Income vs expense summary with net profit calculation.',              'Accounts', 'fas fa-chart-line',           'AccountReports', 'Index', 'Date Range', 30),
    ('Balance Sheet',     'Assets, liabilities & equity snapshot as of a selected date.',       'Accounts', 'fas fa-file-invoice-dollar',  'AccountReports', 'Index', 'As-Of Date', 40),
    ('Voucher Register',  'All vouchers filtered by type & status for any period.',             'Accounts', 'fas fa-receipt',              'AccountReports', 'Index', 'Date Range', 50);
    PRINT 'Accounts reports seeded.';
END
GO

-- ─── Seed: Inventory ──────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM ReportCatalog WHERE Category = 'Inventory')
BEGIN
    INSERT INTO ReportCatalog (ReportName, Description, Category, Icon, ControllerName, ActionName, FilterType, DisplayOrder)
    VALUES
    ('Stock Status',      'Current stock levels across all products and locations.',             'Inventory', 'fas fa-boxes',               'InventoryReports', 'Index', 'Snapshot',       10),
    ('Stock Movement',    'Running ledger of stock-in & stock-out movements per product.',      'Inventory', 'fas fa-exchange-alt',         'InventoryReports', 'Index', 'Per Product',    20),
    ('Low Stock Alert',   'Items below reorder level requiring immediate replenishment.',        'Inventory', 'fas fa-exclamation-triangle', 'InventoryReports', 'Index', 'Alert',          30),
    ('Batch Expiry',      'Batches expiring soon or already expired with total value.',          'Inventory', 'fas fa-calendar-times',       'InventoryReports', 'Index', 'Threshold Days', 40);
    PRINT 'Inventory reports seeded.';
END
GO

-- ─── Seed: Sales & Purchase ───────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM ReportCatalog WHERE Category = 'Sales & Purchase')
BEGIN
    INSERT INTO ReportCatalog (ReportName, Description, Category, Icon, ControllerName, ActionName, FilterType, DisplayOrder)
    VALUES
    ('Monthly Comparative Summary', '12-month sales vs purchases comparison for a selected year.',         'Sales & Purchase', 'fas fa-chart-bar',  'SalesPurchaseReports', 'Index', 'Annual',     10),
    ('Monthly Sales Detail',        'Chronological sales invoices for a selected month.',                  'Sales & Purchase', 'fas fa-file-invoice','SalesPurchaseReports', 'Index', 'Monthly',    20),
    ('Monthly Purchases Detail',    'Chronological purchase invoices for a selected month.',               'Sales & Purchase', 'fas fa-file-signature','SalesPurchaseReports','Index', 'Monthly',    30),
    ('Supplier Payable Aging',      'Outstanding payables in 0-30, 31-60, 61-90, 91+ day buckets per supplier.','Sales & Purchase', 'fas fa-history','SalesPurchaseReports', 'Index', 'As-Of Date', 40);
    PRINT 'Sales & Purchase reports seeded.';
END
GO

-- Verify
SELECT ReportId, ReportName, Category, FilterType, IsActive
FROM ReportCatalog
ORDER BY Category, DisplayOrder;
GO
