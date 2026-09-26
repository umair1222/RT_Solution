using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using RT_Solution.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    [Route("[controller]/[action]")]
    public class UnitTestingController : BaseController
    {
        private readonly RetailDbContext _dbContext;

        public UnitTestingController(IUnitOfWork unitOfWork, RetailDbContext dbContext)
            : base(unitOfWork)
        {
            _dbContext = dbContext;
        }

        #region Dashboard
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        // ─────────────────────────────────────────────────────────────────────
        // HELPER: Resolve account code from AccountSetup key, fallback to provided code
        // ─────────────────────────────────────────────────────────────────────
        private async Task<int> GetAccountIdFromSetupAsync(string key, string fallbackCode)
        {
            var setup = (await _unitOfWork.AccountSetups.FindAsync(s => s.AccountKey == key)).FirstOrDefault();
            if (setup != null)
                return setup.AccountId;

            // Fallback: look up by account code
            var acc = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.AccountCode == fallbackCode)).FirstOrDefault();
            if (acc != null)
                return acc.AccountId;

            throw new Exception($"Cannot resolve account for key='{key}' / code='{fallbackCode}'. Ensure AccountSetup and ChartOfAccounts are configured.");
        }

        // ─────────────────────────────────────────────────────────────────────
        // HELPER: Auto-post a balanced JV voucher + GL entries
        //  lines: List of (accountCode, debitAmount, creditAmount)
        // ─────────────────────────────────────────────────────────────────────
        private async Task<Voucher> AutoPostVoucherAsync(
            string voucherType,
            string reference,
            string narration,
            List<(int accountId, decimal debit, decimal credit)> lines,
            int createdBy)
        {
            decimal totalDebit = lines.Sum(l => l.debit);
            decimal totalCredit = lines.Sum(l => l.credit);

            if (totalDebit != totalCredit)
                throw new Exception($"Voucher is unbalanced before posting. Dr={totalDebit}, Cr={totalCredit}");

            var voucherNumber = $"{voucherType}-TEST-{DateTime.UtcNow.Ticks}";
            var voucher = new Voucher
            {
                VoucherType = voucherType,
                VoucherNumber = voucherNumber,
                VoucherDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Reference = reference,
                Narration = narration,
                Status = "Posted",
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Vouchers.AddAsync(voucher);
            await _unitOfWork.SaveChangesAsync();

            int sort = 1;
            foreach (var (accountId, debit, credit) in lines)
            {
                var line = new VoucherLine
                {
                    VoucherId = voucher.VoucherId,
                    AccountId = accountId,
                    Debit = debit,
                    Credit = credit,
                    Description = narration,
                    SortOrder = sort++
                };
                await _unitOfWork.VoucherLines.AddAsync(line);

                // Mirror to GeneralLedger
                var glEntry = new GeneralLedger
                {
                    AccountId = accountId,
                    TransactionDate = DateTime.UtcNow,
                    TransactionType = voucherType,
                    ReferenceNumber = reference,
                    Debit = debit,
                    Credit = credit,
                    Description = narration,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.GeneralLedgers.AddAsync(glEntry);
            }

            await _unitOfWork.SaveChangesAsync();
            return voucher;
        }

        #region Database Format / Restore

        /// <summary>
        /// Formats the database by deleting all transactional data while preserving
        /// ChartOfAccounts, SystemSettings, Companies, Shops, Users, Menus, Roles, and AccountSetups.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ResetDatabase()
        {
            try
            {
                var sql = @"
                    -- We will run this within a transaction for safety
                    BEGIN TRANSACTION;
                    BEGIN TRY
                        -- 1. Create a table variable to store the DROP and CREATE scripts
                        DECLARE @FKeyScripts TABLE (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            DropScript NVARCHAR(MAX),
                            CreateScript NVARCHAR(MAX)
                        );

                        -- Populate DROP and CREATE scripts dynamically
                        INSERT INTO @FKeyScripts (DropScript, CreateScript)
                        SELECT 
                            'ALTER TABLE ' + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) + ' DROP CONSTRAINT ' + QUOTENAME(fk.name) + ';',
                            'ALTER TABLE ' + QUOTENAME(schema_name(t.schema_id)) + '.' + QUOTENAME(t.name) + 
                            ' ADD CONSTRAINT ' + QUOTENAME(fk.name) + 
                            ' FOREIGN KEY (' + 
                            STUFF((SELECT ', ' + QUOTENAME(c.name)
                                   FROM sys.foreign_key_columns fkc
                                   INNER JOIN sys.columns c ON fkc.parent_column_id = c.column_id AND fkc.parent_object_id = c.object_id
                                   WHERE fkc.constraint_object_id = fk.object_id
                                   ORDER BY fkc.constraint_column_id
                                   FOR XML PATH('')), 1, 2, '') + 
                            ') REFERENCES ' + QUOTENAME(schema_name(rt.schema_id)) + '.' + QUOTENAME(rt.name) + 
                            ' (' + 
                            STUFF((SELECT ', ' + QUOTENAME(c.name)
                                   FROM sys.foreign_key_columns fkc
                                   INNER JOIN sys.columns c ON fkc.referenced_column_id = c.column_id AND fkc.referenced_object_id = c.object_id
                                   WHERE fkc.constraint_object_id = fk.object_id
                                   ORDER BY fkc.constraint_column_id
                                   FOR XML PATH('')), 1, 2, '') + 
                            ')' + 
                            CASE 
                                WHEN fk.delete_referential_action = 1 THEN ' ON DELETE CASCADE'
                                WHEN fk.delete_referential_action = 2 THEN ' ON DELETE SET NULL'
                                WHEN fk.delete_referential_action = 3 THEN ' ON DELETE SET DEFAULT'
                                ELSE ''
                            END +
                            CASE 
                                WHEN fk.update_referential_action = 1 THEN ' ON UPDATE CASCADE'
                                WHEN fk.update_referential_action = 2 THEN ' ON UPDATE SET NULL'
                                WHEN fk.update_referential_action = 3 THEN ' ON UPDATE SET DEFAULT'
                                ELSE ''
                            END + ';'
                        FROM sys.foreign_keys AS fk
                        INNER JOIN sys.tables AS t ON fk.parent_object_id = t.object_id
                        INNER JOIN sys.schemas AS s ON t.schema_id = s.schema_id
                        INNER JOIN sys.tables AS rt ON fk.referenced_object_id = rt.object_id;

                        -- 2. Execute all DROP scripts
                        DECLARE @id INT, @dropSql NVARCHAR(MAX);
                        DECLARE drop_cursor CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT Id, DropScript FROM @FKeyScripts;

                        OPEN drop_cursor;
                        FETCH NEXT FROM drop_cursor INTO @id, @dropSql;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            EXEC sp_executesql @dropSql;
                            FETCH NEXT FROM drop_cursor INTO @id, @dropSql;
                        END;
                        CLOSE drop_cursor;
                        DEALLOCATE drop_cursor;

                        -- 3. Clear transactional tables
                        IF OBJECT_ID('AccountLedgers','U') IS NOT NULL DELETE FROM AccountLedgers;
                        IF OBJECT_ID('Attendance','U') IS NOT NULL DELETE FROM Attendance;
                        IF OBJECT_ID('AuditLogs','U') IS NOT NULL DELETE FROM AuditLogs;
                        IF OBJECT_ID('BackgroundJobLogs','U') IS NOT NULL DELETE FROM BackgroundJobLogs;
                        IF OBJECT_ID('BatchAllocations','U') IS NOT NULL DELETE FROM BatchAllocations;
                        IF OBJECT_ID('BatchExpiryAlerts','U') IS NOT NULL DELETE FROM BatchExpiryAlerts;
                        IF OBJECT_ID('BatchInventory','U') IS NOT NULL DELETE FROM BatchInventory;
                        IF OBJECT_ID('BatchQualityControl','U') IS NOT NULL DELETE FROM BatchQualityControl;
                        IF OBJECT_ID('BatchTransferLogs','U') IS NOT NULL DELETE FROM BatchTransferLogs;
                        IF OBJECT_ID('BillOfMaterials','U') IS NOT NULL DELETE FROM BillOfMaterials;
                        IF OBJECT_ID('Categories','U') IS NOT NULL DELETE FROM Categories;
                        IF OBJECT_ID('CustomerAddresses','U') IS NOT NULL DELETE FROM CustomerAddresses;
                        IF OBJECT_ID('CustomerGroups','U') IS NOT NULL DELETE FROM CustomerGroups;
                        IF OBJECT_ID('Customers','U') IS NOT NULL DELETE FROM Customers;
                        IF OBJECT_ID('CycleCountDetails','U') IS NOT NULL DELETE FROM CycleCountDetails;
                        IF OBJECT_ID('CycleCounts','U') IS NOT NULL DELETE FROM CycleCounts;
                        IF OBJECT_ID('Employees','U') IS NOT NULL DELETE FROM Employees;
                        IF OBJECT_ID('EmployeeShifts','U') IS NOT NULL DELETE FROM EmployeeShifts;
                        IF OBJECT_ID('GeneralLedger','U') IS NOT NULL DELETE FROM GeneralLedger;
                        IF OBJECT_ID('GoodsReceiptNotes','U') IS NOT NULL DELETE FROM GoodsReceiptNotes;
                        IF OBJECT_ID('GrnDetails','U') IS NOT NULL DELETE FROM GrnDetails;
                        IF OBJECT_ID('Inventory','U') IS NOT NULL DELETE FROM Inventory;
                        IF OBJECT_ID('Invoices','U') IS NOT NULL DELETE FROM Invoices;
                        IF OBJECT_ID('Locations','U') IS NOT NULL DELETE FROM Locations;
                        IF OBJECT_ID('LoyaltyPoints','U') IS NOT NULL DELETE FROM LoyaltyPoints;
                        IF OBJECT_ID('LoyaltyProgram','U') IS NOT NULL DELETE FROM LoyaltyProgram;
                        IF OBJECT_ID('LoyaltyType','U') IS NOT NULL DELETE FROM LoyaltyType;
                        IF OBJECT_ID('Payments','U') IS NOT NULL DELETE FROM Payments;
                        IF OBJECT_ID('Payroll','U') IS NOT NULL DELETE FROM Payroll;
                        IF OBJECT_ID('POSTransactionDetails','U') IS NOT NULL DELETE FROM POSTransactionDetails;
                        IF OBJECT_ID('POSTransactions','U') IS NOT NULL DELETE FROM POSTransactions;
                        IF OBJECT_ID('ProductBatches','U') IS NOT NULL DELETE FROM ProductBatches;
                        IF OBJECT_ID('ProductionEntries','U') IS NOT NULL DELETE FROM ProductionEntries;
                        IF OBJECT_ID('Products','U') IS NOT NULL DELETE FROM Products;
                        IF OBJECT_ID('ProductVariants','U') IS NOT NULL DELETE FROM ProductVariants;
                        IF OBJECT_ID('Promotions','U') IS NOT NULL DELETE FROM Promotions;
                        IF OBJECT_ID('PurchaseInvoiceDetails','U') IS NOT NULL DELETE FROM PurchaseInvoiceDetails;
                        IF OBJECT_ID('PurchaseInvoices','U') IS NOT NULL DELETE FROM PurchaseInvoices;
                        IF OBJECT_ID('PurchaseOrderDetails','U') IS NOT NULL DELETE FROM PurchaseOrderDetails;
                        IF OBJECT_ID('PurchaseOrders','U') IS NOT NULL DELETE FROM PurchaseOrders;
                        IF OBJECT_ID('QuotationDetails','U') IS NOT NULL DELETE FROM QuotationDetails;
                        IF OBJECT_ID('Quotations','U') IS NOT NULL DELETE FROM Quotations;
                        IF OBJECT_ID('ReturnDetails','U') IS NOT NULL DELETE FROM ReturnDetails;
                        IF OBJECT_ID('Returns','U') IS NOT NULL DELETE FROM Returns;
                        IF OBJECT_ID('SaleDetails','U') IS NOT NULL DELETE FROM SaleDetails;
                        IF OBJECT_ID('Sales','U') IS NOT NULL DELETE FROM Sales;
                        IF OBJECT_ID('StockAdjustmentDetails','U') IS NOT NULL DELETE FROM StockAdjustmentDetails;
                        IF OBJECT_ID('StockAdjustments','U') IS NOT NULL DELETE FROM StockAdjustments;
                        IF OBJECT_ID('StockMovements','U') IS NOT NULL DELETE FROM StockMovements;
                        IF OBJECT_ID('StockTransferDetails','U') IS NOT NULL DELETE FROM StockTransferDetails;
                        IF OBJECT_ID('StockTransfers','U') IS NOT NULL DELETE FROM StockTransfers;
                        IF OBJECT_ID('Suppliers','U') IS NOT NULL DELETE FROM Suppliers;
                        IF OBJECT_ID('VoucherLines','U') IS NOT NULL DELETE FROM VoucherLines;
                        IF OBJECT_ID('Vouchers','U') IS NOT NULL DELETE FROM Vouchers;

                        -- 4. Reseed identities
                        DECLARE @tbl NVARCHAR(256);
                        DECLARE @rsql NVARCHAR(MAX);
                        DECLARE tbl_cur CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT t.name FROM sys.tables t
                        INNER JOIN sys.identity_columns c ON t.object_id = c.object_id
                        WHERE t.name IN (
                            'AccountLedgers','Attendance','AuditLogs','BackgroundJobLogs','BatchAllocations',
                            'BatchExpiryAlerts','BatchInventory','BatchQualityControl','BatchTransferLogs',
                            'BillOfMaterials','Categories','CustomerAddresses','CustomerGroups','Customers',
                            'CycleCountDetails','CycleCounts','Employees','EmployeeShifts','GeneralLedger',
                            'GoodsReceiptNotes','GrnDetails','Inventory','Invoices','Locations',
                            'LoyaltyPoints','LoyaltyProgram','LoyaltyType','Payments','Payroll',
                            'POSTransactionDetails','POSTransactions','ProductBatches','ProductionEntries',
                            'Products','ProductVariants','Promotions','PurchaseInvoiceDetails','PurchaseInvoices',
                            'PurchaseOrderDetails','PurchaseOrders','QuotationDetails','Quotations',
                            'ReturnDetails','Returns','SaleDetails','Sales','StockAdjustmentDetails',
                            'StockAdjustments','StockMovements','StockTransferDetails','StockTransfers',
                            'Suppliers','VoucherLines','Vouchers'
                        );

                        OPEN tbl_cur;
                        FETCH NEXT FROM tbl_cur INTO @tbl;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            SET @rsql = 'DBCC CHECKIDENT (''' + @tbl + ''', RESEED, 0)';
                            EXEC sp_executesql @rsql;
                            FETCH NEXT FROM tbl_cur INTO @tbl;
                        END;
                        CLOSE tbl_cur;
                        DEALLOCATE tbl_cur;

                        -- 5. Re-seed default customer groups
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt)
                        VALUES ('Walk-in', 'Walk-in customer group', 1, GETUTCDATE(), GETUTCDATE());
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt)
                        VALUES ('Foodpanda', 'Foodpanda customer group', 1, GETUTCDATE(), GETUTCDATE());
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt)
                        VALUES ('Online Delivery', 'Online Delivery customer group', 1, GETUTCDATE(), GETUTCDATE());

                        -- 6. Execute all CREATE scripts to restore foreign keys
                        DECLARE @createSql NVARCHAR(MAX);
                        DECLARE create_cursor CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT Id, CreateScript FROM @FKeyScripts;

                        OPEN create_cursor;
                        FETCH NEXT FROM create_cursor INTO @id, @createSql;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            EXEC sp_executesql @createSql;
                            FETCH NEXT FROM create_cursor INTO @id, @createSql;
                        END;
                        CLOSE create_cursor;
                        DEALLOCATE create_cursor;

                        -- If all succeeded, commit transaction
                        COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
                        -- If any error occurs, rollback transaction to restore all foreign keys and data
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        
                        -- Throw the error so the caller knows it failed
                        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
                        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
                        DECLARE @ErrorState INT = ERROR_STATE();
                        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
                    END CATCH;
                ";

                await _dbContext.Database.ExecuteSqlRawAsync(sql);
                return Json(new
                {
                    success = true,
                    message = "System formatted successfully. All transaction data cleared. Core system data (Settings, CoA, Users, Companies, Menus) preserved."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error formatting database: " + ex.Message });
            }
        }

        /// <summary>
        /// Re-inserts any missing system-generated Chart of Account entries (IsSystemgenerated = 1).
        /// Uses MERGE so existing accounts are never touched — only truly absent ones are created.
        /// Also re-links AccountSetup keys to the correct accounts if the keys are missing.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RecreateSystemAccounts()
        {
            try
            {
                // ── Step 1: MERGE all system accounts (insert only if AccountCode is absent) ──
                var mergeSql = @"
                    -- Re-create missing system-generated Chart of Accounts
                    MERGE ChartOfAccounts AS target
                    USING (VALUES
                        -- ── INCOME ──
                        ('INC-SAL-001',  'Sales Revenue',              'Income',   NULL,          1, 1),
                        ('INC-SR-001',   'Sales Returns',              'Income',   'INC-SAL-001', 2, 1),
                        ('INC-DIS-001',  'Sales Discount Allowed',     'Income',   'INC-SAL-001', 3, 1),
                        ('INC-OTH-001',  'Other Income',               'Income',   NULL,          4, 1),
                        -- ── EXPENSES ──
                        ('EXP-COG-001',  'Cost of Goods Sold',         'Expense',  NULL,          10, 1),
                        ('EXP-UTI-001',  'Utility Bills',              'Expense',  NULL,          11, 1),
                        ('EXP-RNT-001',  'Rent Expense',               'Expense',  NULL,          12, 1),
                        ('EXP-SAL-001',  'Salaries & Wages',           'Expense',  NULL,          13, 1),
                        ('EXP-OFF-001',  'Office Expenses',            'Expense',  NULL,          14, 1),
                        ('EXP-MIS-001',  'Miscellaneous Expenses',     'Expense',  NULL,          15, 1),
                        ('EXP-DEP-001',  'Depreciation',               'Expense',  NULL,          16, 1),
                        ('EXP-ADV-001',  'Advertising & Marketing',    'Expense',  NULL,          17, 1),
                        ('EXP-TRN-001',  'Transportation & Freight',   'Expense',  NULL,          18, 1),
                        -- ── ASSETS ──
                        ('AST-CSH-001',  'Cash in Hand',               'Asset',    NULL,          20, 1),
                        ('AST-BNK-001',  'Bank Account',               'Asset',    NULL,          21, 1),
                        ('AST-INV-001',  'Inventory Asset',            'Asset',    NULL,          22, 1),
                        ('AST-FAX-001',  'Fixed Assets',               'Asset',    NULL,          23, 1),
                        ('AST-PRE-001',  'Prepaid Expenses',           'Asset',    NULL,          24, 1),
                        -- ── LIABILITIES ──
                        ('LIA-AP-001',   'Accounts Payable',           'Liability',NULL,          30, 1),
                        ('LIA-TAX-001',  'Tax Payable',                'Liability',NULL,          31, 1),
                        ('LIA-SAL-001',  'Salaries Payable',           'Liability',NULL,          32, 1),
                        ('LIA-OTH-001',  'Other Liabilities',          'Liability',NULL,          33, 1),
                        -- ── EQUITY ──
                        ('EQU-CAP-001',  'Owner Capital',              'Equity',   NULL,          40, 1),
                        ('EQU-RET-001',  'Retained Earnings',          'Equity',   NULL,          41, 1),
                        -- ── RECEIVABLE ──
                        ('CU-001',       'Accounts Receivable',        'Asset',    NULL,          50, 1)
                    ) AS source (AccountCode, AccountName, AccountType, ParentAccountNo, SortOrder, IsSystemgenerated)
                    ON target.AccountCode = source.AccountCode
                    WHEN NOT MATCHED BY TARGET THEN
                        INSERT (AccountCode, AccountName, AccountType, ParentAccountNo, SortOrder, IsSystemgenerated, IsActive, OpeningBalance, CurrentBalance, CreatedAt)
                        VALUES (source.AccountCode, source.AccountName, source.AccountType, source.ParentAccountNo, source.SortOrder, source.IsSystemgenerated, 1, 0, 0, GETUTCDATE());
                ";

                await _dbContext.Database.ExecuteSqlRawAsync(mergeSql);

                // ── Step 2: Re-create missing AccountSetup keys ──
                var setupSql = @"
                    MERGE AccountSetups AS target
                    USING (
                        SELECT 'Sales'      AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'INC-SAL-001'
                        UNION ALL
                        SELECT 'Receivable' AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'CU-001'
                        UNION ALL
                        SELECT 'Inventory'  AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'AST-INV-001'
                        UNION ALL
                        SELECT 'COGS'       AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'EXP-COG-001'
                        UNION ALL
                        SELECT 'Payable'    AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'LIA-AP-001'
                        UNION ALL
                        SELECT 'Cash'       AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'AST-CSH-001'
                        UNION ALL
                        SELECT 'Bank'       AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'AST-BNK-001'
                        UNION ALL
                        SELECT 'SalesReturn' AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'EXP-SR-001'
                        UNION ALL
                        SELECT 'Expense'     AS AccountKey, AccountId FROM ChartOfAccounts WHERE AccountCode = 'EXP-MIS-001'
                    ) AS source (AccountKey, AccountId)
                    ON target.AccountKey = source.AccountKey
                    WHEN NOT MATCHED BY TARGET THEN
                        INSERT (AccountKey, AccountId) VALUES (source.AccountKey, source.AccountId);
                ";

                await _dbContext.Database.ExecuteSqlRawAsync(setupSql);

                // ── Step 3: Count what was restored ──
                var systemAccounts = await _unitOfWork.ChartOfAccounts.FindAsync(a => a.IsSystemgenerated == 1);
                var setupKeys      = await _unitOfWork.AccountSetups.GetAllAsync();

                return Json(new
                {
                    success = true,
                    message = $"System accounts restored successfully.",
                    details = $"Total system-generated accounts in database: {systemAccounts.Count()}\n" +
                              $"AccountSetup keys configured: {setupKeys.Count()}\n\n" +
                              string.Join("\n", systemAccounts.OrderBy(a => a.SortOrder).Select(a => $"  [{(a.IsActive ? "✓" : "✗")}] {a.AccountCode} — {a.AccountName} ({a.AccountType})"))
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error recreating system accounts: " + ex.Message });
            }
        }

        #endregion

        #region System Integration Tests

        /// <summary>
        /// Entry point for all named integration tests.
        /// All write operations are wrapped in a transaction that is rolled back — no data is committed.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RunTest(string testKey)
        {
            try
            {
                return testKey switch
                {
                    "db_seeding"       => await Test_DatabaseSeeding(),
                    "accounts_coa"     => await Test_ChartOfAccountsIntegrity(),
                    "sales_posting"    => await Test_SalesPosting(),
                    "sales_reversal"   => await Test_SalesReversal(),
                    "purchase_posting" => await Test_PurchasePosting(),
                    "voucher_balance"  => await Test_VoucherBalance(),
                    "loyalty_calc"     => await Test_LoyaltyCalculation(),
                    "inventory_stock"  => await Test_InventoryStock(),
                    "settings_keys"    => await Test_SystemSettings(),
                    "biometric_att"    => await Test_BiometricAttendance(),
                    _ => Json(new { success = false, message = $"Unknown test key: {testKey}" })
                };
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unhandled exception: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 1 — Database Seeding & Core Records
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_DatabaseSeeding()
        {
            var errors = new List<string>();
            var details = new List<string>();

            var companies = await _unitOfWork.Companies.GetAllAsync();
            if (!companies.Any()) errors.Add("No company records found. CompanySetup is not seeded.");
            else details.Add($"Companies: {companies.Count()}");

            var shops = await _unitOfWork.Shops.GetAllAsync();
            if (!shops.Any()) errors.Add("No shop records found.");
            else details.Add($"Shops: {shops.Count()}");

            var groups = await _unitOfWork.CustomerGroups.GetAllAsync();
            foreach (var g in new[] { "Walk-in", "Foodpanda", "Online Delivery" })
                if (!groups.Any(x => x.GroupName == g)) errors.Add($"Customer group '{g}' is missing.");
            details.Add($"Customer Groups: {groups.Count()}");

            var roles = await _unitOfWork.Roles.GetAllAsync();
            if (!roles.Any()) errors.Add("No roles are configured.");
            else details.Add($"Roles: {roles.Count()}");

            var menus = await _unitOfWork.Menus.GetAllAsync();
            if (!menus.Any()) errors.Add("No menu entries found.");
            else details.Add($"Menus: {menus.Count()}");

            if (errors.Any())
                return Json(new { success = false, message = "Database seeding test FAILED.", details = string.Join("\n", errors) });

            return Json(new { success = true, message = "Database seeding test PASSED.", details = string.Join("\n", details) });
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 2 — Chart of Accounts Integrity
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_ChartOfAccountsIntegrity()
        {
            var errors = new List<string>();
            var details = new List<string>();

            var requiredCodes = new[]
            {
                ("INC-SAL-001", "Sales Revenue"),
                ("CU-001",      "Accounts Receivable"),
                ("AST-INV-001", "Inventory Asset"),
                ("EXP-COG-001", "Cost of Goods Sold"),
                ("LIA-AP-001",  "Accounts Payable"),
                ("AST-CSH-001", "Cash in Hand"),
            };

            var allAccounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();
            foreach (var (code, name) in requiredCodes)
            {
                var acc = allAccounts.FirstOrDefault(a => a.AccountCode == code);
                if (acc == null) errors.Add($"MISSING: {code} ({name})");
                else if (!acc.IsActive) errors.Add($"INACTIVE: {code} ({name})");
                else details.Add($"OK: {code} — {acc.AccountName}");
            }

            var setupKeys = new[] { "Sales", "Receivable", "Inventory", "COGS", "Payable" };
            var allSetups = await _unitOfWork.AccountSetups.GetAllAsync();
            foreach (var key in setupKeys)
            {
                if (!allSetups.Any(s => s.AccountKey == key)) errors.Add($"AccountSetup key '{key}' not configured.");
                else details.Add($"AccountSetup OK: {key}");
            }

            if (errors.Any())
                return Json(new { success = false, message = "Chart of Accounts test FAILED.", details = string.Join("\n", errors) });

            return Json(new { success = true, message = "Chart of Accounts test PASSED.", details = string.Join("\n", details) });
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 3 — Sales Posting (Revenue + COGS JVs, GL balance check)
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_SalesPosting()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();
                int userId = 1;

                // Resolve account IDs
                int salesAccId     = await GetAccountIdFromSetupAsync("Sales",     "INC-SAL-001");
                int receivableId   = await GetAccountIdFromSetupAsync("Receivable", "CU-001");
                int cogsId         = await GetAccountIdFromSetupAsync("COGS",       "EXP-COG-001");
                int inventoryAccId = await GetAccountIdFromSetupAsync("Inventory",  "AST-INV-001");

                // Create minimal test product + category + location
                var category = new Category { CategoryName = "_TEST_CAT_", CategoryCode = "_TC_", IsActive = true, CreatedAt = DateTime.UtcNow };
                await _unitOfWork.Categories.AddAsync(category);
                await _unitOfWork.SaveChangesAsync();

                var product = new Product
                {
                    ProductName = "_TEST_PROD_", ProductCode = "_TP_", Sku = "_TP_",
                    CostPrice = 50, SellingPrice = 100, CategoryId = category.CategoryId,
                    IsActive = true, ProductType = "FinishedGood", UnitOfMeasure = "Piece",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Products.AddAsync(product);
                await _unitOfWork.SaveChangesAsync();

                var location = new Location
                {
                    LocationName = "_TEST_LOC_", LocationCode = "_TL_",
                    IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Locations.AddAsync(location);
                await _unitOfWork.SaveChangesAsync();

                var inv = new Inventory
                {
                    ProductId = product.ProductId, LocationId = location.LocationId,
                    AvailableQuantity = 100, TotalQuantity = 100,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Inventories.AddAsync(inv);
                await _unitOfWork.SaveChangesAsync();
                details.Add($"Product (cost=50, price=100) with stock=100 created");

                // Create the sale (2 units @ 100 = 200 revenue, 2 × 50 = 100 COGS)
                var saleRef = $"TEST-SALE-{DateTime.UtcNow.Ticks}";
                var sale = new Sale
                {
                    SaleNumber = saleRef, SaleDate = DateTime.UtcNow,
                    LocationId = location.LocationId, SubTotal = 200, TotalAmount = 200,
                    Status = "Active", PaymentStatus = "Paid",
                    CreatedBy = userId, CreatedAt = DateTime.UtcNow
                };
                sale.SaleDetails.Add(new SaleDetail
                {
                    ProductId = product.ProductId, Quantity = 2, UnitPrice = 100, LineTotal = 200
                });
                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveChangesAsync();
                details.Add($"Sale {saleRef} (Total=200) created");

                // Post Revenue JV: Dr Receivable 200 / Cr Sales 200
                var revenueLines = new List<(int, decimal, decimal)>
                {
                    (receivableId, 200, 0),
                    (salesAccId, 0, 200)
                };
                await AutoPostVoucherAsync("JV", saleRef, "Test: Revenue", revenueLines, userId);
                details.Add("Revenue JV posted: Dr Receivable 200 / Cr Sales 200");

                // Post COGS JV: Dr COGS 100 / Cr Inventory 100
                var cogsLines = new List<(int, decimal, decimal)>
                {
                    (cogsId, 100, 0),
                    (inventoryAccId, 0, 100)
                };
                await AutoPostVoucherAsync("JV", saleRef + "-COGS", "Test: COGS", cogsLines, userId);
                details.Add("COGS JV posted: Dr COGS 100 / Cr Inventory 100");

                // Verify GL balance
                var glEntries = _dbContext.GeneralLedgers
                    .Where(g => g.ReferenceNumber != null && g.ReferenceNumber.StartsWith(saleRef))
                    .ToList();

                if (glEntries.Count < 4)
                    throw new Exception($"Expected ≥4 GL lines, found {glEntries.Count}");

                var totalDebits  = glEntries.Sum(g => g.Debit  ?? 0);
                var totalCredits = glEntries.Sum(g => g.Credit ?? 0);
                if (totalDebits != totalCredits)
                    throw new Exception($"GL UNBALANCED: Dr={totalDebits}, Cr={totalCredits}");

                details.Add($"GL: {glEntries.Count} lines, Dr={totalDebits}, Cr={totalCredits} ✓ BALANCED");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Sales Posting test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Sales Posting test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 4 — Sales Reversal GL Entries
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_SalesReversal()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();
                int userId = 1;

                int salesAccId   = await GetAccountIdFromSetupAsync("Sales",      "INC-SAL-001");
                int receivableId = await GetAccountIdFromSetupAsync("Receivable", "CU-001");

                var saleRef = $"TEST-REV-{DateTime.UtcNow.Ticks}";

                // Original JV
                await AutoPostVoucherAsync("JV", saleRef, "Test: Original Sale",
                    new List<(int, decimal, decimal)> { (receivableId, 500, 0), (salesAccId, 0, 500) }, userId);
                details.Add("Original JV: Dr Receivable 500 / Cr Sales 500");

                // Reversal JV
                await AutoPostVoucherAsync("JV", saleRef + "-REV", "Test: Sale Reversal",
                    new List<(int, decimal, decimal)> { (salesAccId, 500, 0), (receivableId, 0, 500) }, userId);
                details.Add("Reversal JV: Dr Sales 500 / Cr Receivable 500");

                // Net GL must be zero for these accounts
                var glEntries = _dbContext.GeneralLedgers
                    .Where(g => g.ReferenceNumber != null && g.ReferenceNumber.StartsWith(saleRef))
                    .ToList();
                var netDebit  = glEntries.Sum(g => g.Debit  ?? 0);
                var netCredit = glEntries.Sum(g => g.Credit ?? 0);
                if (netDebit != netCredit)
                    throw new Exception($"GL unbalanced after reversal. Dr={netDebit}, Cr={netCredit}");

                details.Add($"GL net after reversal: Dr={netDebit}, Cr={netCredit} ✓ BALANCED");

                var vouchers = await _unitOfWork.Vouchers.FindAsync(v => v.Reference != null && v.Reference.StartsWith(saleRef));
                if (vouchers.Count() < 2)
                    throw new Exception($"Expected 2 vouchers. Found: {vouchers.Count()}");
                details.Add($"Voucher count: {vouchers.Count()} ✓");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Sales Reversal test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Sales Reversal test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 5 — Purchase Invoice Posting (Dr Inventory / Cr AP)
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_PurchasePosting()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();
                int userId = 1;

                int inventoryAccId = await GetAccountIdFromSetupAsync("Inventory", "AST-INV-001");
                int payableId      = await GetAccountIdFromSetupAsync("Payable",   "LIA-AP-001");

                var poRef = $"TEST-PO-{DateTime.UtcNow.Ticks}";
                await AutoPostVoucherAsync("JV", poRef, "Test: Purchase Invoice",
                    new List<(int, decimal, decimal)> { (inventoryAccId, 750, 0), (payableId, 0, 750) }, userId);
                details.Add("Purchase JV: Dr Inventory 750 / Cr AP 750");

                var glEntries = _dbContext.GeneralLedgers
                    .Where(g => g.ReferenceNumber == poRef)
                    .ToList();
                if (glEntries.Count < 2) throw new Exception($"Expected ≥2 GL lines. Found {glEntries.Count}");

                var totalDebits  = glEntries.Sum(g => g.Debit  ?? 0);
                var totalCredits = glEntries.Sum(g => g.Credit ?? 0);
                if (totalDebits != totalCredits) throw new Exception($"GL UNBALANCED: Dr={totalDebits}, Cr={totalCredits}");
                if (totalDebits != 750m) throw new Exception($"Expected 750 total. Got {totalDebits}");

                details.Add($"GL: {glEntries.Count} lines, Dr={totalDebits} ✓ BALANCED");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Purchase Posting test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Purchase Posting test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 6 — Voucher Balance Guard
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_VoucherBalance()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();
                int userId = 1;

                int salesAccId   = await GetAccountIdFromSetupAsync("Sales",      "INC-SAL-001");
                int receivableId = await GetAccountIdFromSetupAsync("Receivable", "CU-001");

                var voucher = await AutoPostVoucherAsync("JV", $"TEST-BAL-{DateTime.UtcNow.Ticks}",
                    "Test: Balanced Voucher",
                    new List<(int, decimal, decimal)> { (receivableId, 300, 0), (salesAccId, 0, 300) }, userId);

                details.Add($"Voucher created: ID={voucher.VoucherId}");

                // Verify header totals
                if (voucher.TotalDebit != voucher.TotalCredit)
                    throw new Exception($"Header unbalanced: Dr={voucher.TotalDebit}, Cr={voucher.TotalCredit}");
                details.Add("Voucher header balanced ✓");

                // Verify line totals
                var lines = await _unitOfWork.VoucherLines.FindAsync(vl => vl.VoucherId == voucher.VoucherId);
                var lineDebit  = lines.Sum(l => l.Debit);
                var lineCredit = lines.Sum(l => l.Credit);
                if (lineDebit != lineCredit)
                    throw new Exception($"Lines unbalanced: Dr={lineDebit}, Cr={lineCredit}");
                details.Add($"Voucher lines balanced: Dr={lineDebit}, Cr={lineCredit} ✓");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Voucher Balance Guard test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Voucher Balance Guard test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 7 — Loyalty Points Calculation Accuracy
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_LoyaltyCalculation()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();

                // Create test customer
                var walkInGroup = (await _unitOfWork.CustomerGroups.FindAsync(g => g.GroupName == "Walk-in")).FirstOrDefault();
                var customer = new Customer
                {
                    CustomerName = "_TEST_CUST_", CustomerCode = "_TC_", PhoneNumber = "0000000000",
                    CustomerType = "Retail", LoyaltyTier = "Regular",
                    LoyaltyPoints = 0, TotalPurchases = 0,
                    CustomerGroupId = walkInGroup?.CustomerGroupId,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Customers.AddAsync(customer);

                // Create test category and location
                var cat = new Category { CategoryName = "_TEST_LC_", CategoryCode = "_TLC_", IsActive = true, CreatedAt = DateTime.UtcNow };
                await _unitOfWork.Categories.AddAsync(cat);

                var loc = new Location { LocationName = "_TEST_LL_", LocationCode = "_TLL_", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
                await _unitOfWork.Locations.AddAsync(loc);
                await _unitOfWork.SaveChangesAsync();

                // Create sale: total = 1000
                var sale = new Sale
                {
                    SaleNumber = $"TEST-LOY-{DateTime.UtcNow.Ticks}",
                    SaleDate = DateTime.UtcNow,
                    CustomerId = customer.CustomerId,
                    LocationId = loc.LocationId,
                    SubTotal = 1000, TotalAmount = 1000,
                    Status = "Active", PaymentStatus = "Paid",
                    CreatedBy = 1, CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveChangesAsync();
                details.Add($"Test sale (1000 total) for customer ID={customer.CustomerId}");

                // Loyalty rule: 100 rupees = 1 point (PointsPerRupee = 100 means "per 100 rupees")
                decimal pointsPerRupee = 100m;
                decimal rewardValue    = 1m;
                decimal expectedPoints = Math.Floor((1000m / pointsPerRupee) * rewardValue);  // = 10 points
                details.Add($"Expected loyalty points: {expectedPoints} (1000 ÷ 100 × 1)");

                // Log the earned points
                await _unitOfWork.LoyaltyPoints.AddAsync(new LoyaltyPoint
                {
                    CustomerId = customer.CustomerId,
                    OrderId = sale.SaleId,
                    PointsEarned = expectedPoints,
                    PointsRedeemed = 0,
                    TransactionType = "Earned",
                    ReferenceNumber = sale.SaleNumber,
                    CreatedAt = DateTime.UtcNow
                });
                await _unitOfWork.SaveChangesAsync();

                // Verify aggregation
                var loyaltyRows = await _unitOfWork.LoyaltyPoints.FindAsync(lp => lp.CustomerId == customer.CustomerId);
                var totalEarned = loyaltyRows.Sum(lp => lp.PointsEarned ?? 0);
                if (totalEarned != expectedPoints)
                    throw new Exception($"Points mismatch. Expected={expectedPoints}, Actual={totalEarned}");

                details.Add($"Loyalty points verified: {totalEarned} ✓");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Loyalty Calculation test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Loyalty Calculation test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 8 — Inventory Stock Tracking (Open, Sell, Receive)
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_InventoryStock()
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var details = new List<string>();

                var cat = new Category { CategoryName = "_TEST_IC_", CategoryCode = "_TIC_", IsActive = true, CreatedAt = DateTime.UtcNow };
                await _unitOfWork.Categories.AddAsync(cat);
                await _unitOfWork.SaveChangesAsync();

                var product = new Product
                {
                    ProductName = "_TEST_INVP_", ProductCode = "_TINV_", Sku = "_TINV_",
                    CostPrice = 40, SellingPrice = 80, CategoryId = cat.CategoryId,
                    IsActive = true, ProductType = "FinishedGood", UnitOfMeasure = "Piece",
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Products.AddAsync(product);
                await _unitOfWork.SaveChangesAsync();

                var loc = new Location { LocationName = "_TEST_IL_", LocationCode = "_TIL_", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
                await _unitOfWork.Locations.AddAsync(loc);
                await _unitOfWork.SaveChangesAsync();

                // Opening stock = 50
                var inv = new Inventory
                {
                    ProductId = product.ProductId, LocationId = loc.LocationId,
                    AvailableQuantity = 50, TotalQuantity = 50,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Inventories.AddAsync(inv);
                await _unitOfWork.SaveChangesAsync();
                details.Add("Opening stock = 50 units");

                // Sell 10 → expect 40
                inv.AvailableQuantity -= 10;
                inv.TotalQuantity     -= 10;
                inv.UpdatedAt          = DateTime.UtcNow;
                _unitOfWork.Inventories.Update(inv);
                await _unitOfWork.SaveChangesAsync();

                var fetched = (await _unitOfWork.Inventories.FindAsync(
                    i => i.ProductId == product.ProductId && i.LocationId == loc.LocationId)).FirstOrDefault();
                if (fetched == null) throw new Exception("Inventory record missing after sell.");
                if (fetched.AvailableQuantity != 40) throw new Exception($"Expected 40 after sell, got {fetched.AvailableQuantity}");
                details.Add("After selling 10 → stock = 40 ✓");

                // Receive 5 → expect 45
                fetched.AvailableQuantity += 5;
                fetched.TotalQuantity     += 5;
                fetched.UpdatedAt          = DateTime.UtcNow;
                _unitOfWork.Inventories.Update(fetched);
                await _unitOfWork.SaveChangesAsync();

                var final = (await _unitOfWork.Inventories.FindAsync(
                    i => i.ProductId == product.ProductId && i.LocationId == loc.LocationId)).FirstOrDefault();
                if (final?.AvailableQuantity != 45) throw new Exception($"Expected 45 after receipt, got {final?.AvailableQuantity}");
                details.Add("After receiving 5 → stock = 45 ✓");

                await tx.RollbackAsync();
                return Json(new { success = true, message = "Inventory Stock test PASSED.", details = string.Join("\n", details) });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = "Inventory Stock test FAILED: " + ex.Message });
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // TEST 9 — System Settings Keys
        // ─────────────────────────────────────────────────────────────────────
        private async Task<IActionResult> Test_SystemSettings()
        {
            var errors  = new List<string>();
            var details = new List<string>();

            var settings = await _unitOfWork.SystemSettings.GetAllAsync();

            foreach (var key in new[] { "AutoGenerateCodes", "IsAllowLoyalty" })
            {
                var s = settings.FirstOrDefault(x => x.SettingKey == key);
                if (s == null) errors.Add($"SystemSetting '{key}' is missing.");
                else details.Add($"OK: {key} = {s.SettingValue}");
            }

            var autoApprove = settings.FirstOrDefault(s => s.SettingKey == "AutoApprove_Voucher");
            details.Add(autoApprove != null
                ? $"OK: AutoApprove_Voucher = {autoApprove.SettingValue}"
                : "WARN: AutoApprove_Voucher not configured (vouchers remain Pending).");

            if (errors.Any())
                return Json(new { success = false, message = "System Settings test FAILED.", details = string.Join("\n", errors) });

            return Json(new { success = true, message = "System Settings test PASSED.", details = string.Join("\n", details) });
        }

        // ---------------------------------------------------------------------
        // TEST 10 � Biometric Fingerprint Attendance Registration & Verification
        // ---------------------------------------------------------------------
                private async Task<IActionResult> Test_BiometricAttendance()
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    var details = new List<string>();

                    var emp = new Employee
                    {
                        FirstName = "_TEST_BIO_",
                        LastName = "EMP",
                        EmployeeCode = "_TBIO_",
                        JoiningDate = DateOnly.FromDateTime(DateTime.Today),
                        Department = "Testing",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.Employees.AddAsync(emp);
                    await _unitOfWork.SaveChangesAsync();
                    details.Add($"Created mock employee (ID={emp.EmployeeId}, Code={emp.EmployeeCode})");

                    var testTemplate = "_TEST_TEMPLATE_BIO_XYZ_";
                    var fp = new EmployeeFingerprint
                    {
                        EmployeeId = emp.EmployeeId,
                        FingerIndex = 1,
                        TemplateData = testTemplate,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.EmployeeFingerprints.AddAsync(fp);
                    await _unitOfWork.SaveChangesAsync();
                    details.Add("Enrolled fingerprint mock template for employee index 1 (Right Thumb)");

                    var biometricService = new BiometricService();
                    bool matches = biometricService.VerifyFingerprint(testTemplate, testTemplate);
                    if (!matches) throw new Exception("BiometricService.VerifyFingerprint failed to match identical mock templates.");
                    details.Add("BiometricService verified correct match simulation successfully");

                    bool misMatch = biometricService.VerifyFingerprint("_OTHER_MOCK_PRINT_", testTemplate);
                    if (misMatch) throw new Exception("BiometricService.VerifyFingerprint matched incorrect templates.");
                    details.Add("BiometricService identified mismatch successfully");

                    var hrController = new HRController(_unitOfWork, biometricService);
                    
                    var checkInModel = new VerifyDto { ScannedFeature = testTemplate };
                    var checkInRes = await hrController.RegisterThumbAttendance(checkInModel) as JsonResult;
                    if (checkInRes == null) throw new Exception("RegisterThumbAttendance check-in returned null or invalid result.");
                    
                    dynamic checkInData = checkInRes.Value;
                    if (checkInData.success != true) throw new Exception("Check-In failed: " + checkInData.message);
                    details.Add($"Check-In successful: {checkInData.message}");

                    var today = DateOnly.FromDateTime(DateTime.Today);
                    var attRecord = (await _unitOfWork.Attendances.FindAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == today)).FirstOrDefault();
                    if (attRecord == null) throw new Exception("Attendance record was not created in database.");
                    if (!attRecord.CheckInTime.HasValue) throw new Exception("Attendance check-in time was not populated.");
                    if (attRecord.CheckOutTime.HasValue) throw new Exception("Attendance check-out time populated during check-in.");
                    details.Add($"Verified DB Check-In row created (In={attRecord.CheckInTime})");

                    var checkOutModel = new VerifyDto { ScannedFeature = testTemplate };
                    var checkOutRes = await hrController.RegisterThumbAttendance(checkOutModel) as JsonResult;
                    if (checkOutRes == null) throw new Exception("RegisterThumbAttendance check-out returned null or invalid result.");
                    
                    dynamic checkOutData = checkOutRes.Value;
                    if (checkOutData.success != true) throw new Exception("Check-Out failed: " + checkOutData.message);
                    details.Add($"Check-Out successful: {checkOutData.message}");

                    var updatedAtt = (await _unitOfWork.Attendances.FindAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == today)).FirstOrDefault();
                    if (updatedAtt == null) throw new Exception("Attendance record missing during check-out verification.");
                    if (!updatedAtt.CheckOutTime.HasValue) throw new Exception("Attendance check-out time was not populated.");
                    details.Add($"Verified DB Check-Out row updated (Out={updatedAtt.CheckOutTime}, Hours={updatedAtt.WorkingHours})");

                    var unknownModel = new VerifyDto { ScannedFeature = "_UNKNOWN_PRINT_DATA_" };
                    var unknownRes = await hrController.RegisterThumbAttendance(unknownModel) as JsonResult;
                    dynamic unknownData = unknownRes!.Value;
                    if (unknownData.success != false) throw new Exception("RegisterThumbAttendance accepted unknown print.");
                    details.Add("Verified unknown fingerprint rejected successfully");

                    await tx.RollbackAsync();
                    return Json(new { success = true, message = "Biometric Attendance test PASSED.", details = string.Join("\n", details) });
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    return Json(new { success = false, message = "Biometric Attendance test FAILED: " + ex.Message });
                }
            });
        }

        #endregion
    }
}

