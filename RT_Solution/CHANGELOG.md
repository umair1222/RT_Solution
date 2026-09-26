# CHANGELOG — Retail Management Solution (RT_Solution)

This document is the **complete project history** for the RT_Solution Retail Management System. It covers every module, feature built, bug fixed, and code change made to the system — including the full database schema history via Entity Framework Core migrations.

---

## 📦 Project Overview

A full-stack, enterprise-grade Retail ERP and POS system built in **ASP.NET Core 8.0 MVC** backed by **SQL Server** via Entity Framework Core. The system uses a clean three-layer architecture (`DataBaseLayer` → `ImplementationLayer` → `RT_Solution`), the **Repository + Unit of Work** design pattern, **session-based authentication**, and automatic **double-entry accounting** for every financial transaction.

---

## 🗂️ Module Inventory (All Built Features)

### 🔐 Authentication & Session Management
| Component | File |
|---|---|
| Login/Logout controller | [LoginController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/LoginController.cs) |
| Session keys stored | `UserId`, `Username`, `FullName`, `Email`, `RoleId`, `RoleName`, `Department`, `ProfileImage`, `CompanyId`, `ShopId` |

**Flow**: Login POST validates username/password from `Users` table → stores session keys → redirects to Dashboard. Logout clears all session keys.

---

### 🏠 Dashboard
| Component | File |
|---|---|
| Controller | [DashboardController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/DashboardController.cs) |

---

### ⚙️ Definition / Master Data Setup
| Screen | File | Key Features |
|---|---|---|
| Products | [ProductForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/ProductForm.cshtml) | Create/Edit products with variant support, BOM flag, batch tracking, image upload, cost/selling price |
| Product List | [ProductList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/ProductList.cshtml) | DataTable with inline delete |
| Categories | [CategoryForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/CategoryForm.cshtml) | Create parent categories |
| Sub-Categories | [SubCategoryForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/SubCategoryForm.cshtml) | Assign to parent category |
| Units of Measure | [UnitOfMeasureForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/UnitOfMeasureForm.cshtml) | Base units (kg, L, pcs) |
| UoM Conversions | [UnitOfMeasureConversionForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/UnitOfMeasureConversionForm.cshtml) | Conversion factors between units |
| Suppliers | [SupplierForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/SupplierForm.cshtml) | Supplier profile + auto GL account creation (`AP-S-{code}`) |
| Locations | [LocationForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/LocationForm.cshtml) | Warehouse / branch inventory locations |
| Pricing Templates | [PricingTemplate.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/PricingTemplate.cshtml) | Product-level cost/selling price overrides per variant |
| Bill of Materials | [BOMSetup.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/BOMSetup.cshtml) | Component quantities for production/assembly |
| Employees | [EmployeeForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/EmployeeForm.cshtml) | HR employee master records |
| Company & Shop | [CompanySetup.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/CompanySetup.cshtml) | Multi-company, multi-shop support |
| System Settings | [SystemSettingForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/SystemSettingForm.cshtml) | Key-value global settings (e.g. `AutoGenerateCodes`, `IsAllowLoyalty`) |
| Global Settings | [Settings.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Definition/Settings.cshtml) | Admin panel to format/reset the database |

**Controller**: [DefinitionController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/DefinitionController.cs) (92 KB — largest controller)

---

### 🛒 Point of Sale (POS) & Sales Management
| Component | File |
|---|---|
| POS Terminal | [SalesForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/SalesForm.cshtml) |
| Sales List | [SalesList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/SalesList.cshtml) |
| Controller Actions | [InventoryController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/InventoryController.cs) — `SalesForm()`, `UpsertSale()`, `DeleteSale()` |

**Key POS Features**:
- 🔍 **Product search** with live filter and barcode scan support
- 🛒 **Cart management**: add, remove, adjust quantities in-browser
- 💰 **Checkout modal** with:
  - **Payment methods**: Cash (`Paid_Cash`), Credit/Debit Card (`Paid_Card`), Unpaid/Credit (`Unpaid`)
  - **Amount tendered** & automatic change-due calculation
  - **Discount %** and **Tax %** line items
  - Loyalty points redemption slider
- 🔄 **Hold & Recall sale** functionality (park a transaction, serve next customer)
- 👤 **Customer lookup/creation** inline from POS
- 📦 **FEFO Batch Auto-Allocation**: stock deducted from batches in First-Expiry-First-Out order
- 📊 **Accounting auto-post on checkout**:
  - Dr Receivable / Cr Sales Revenue (JV voucher)
  - Dr COGS / Cr Inventory (JV voucher for cost of goods sold)
- 🧾 **Cashier selector** (CreatedBy mapped to `Users` table)
- **Server-side price enforcement**: Unit prices are re-fetched from `PricingTemplates`/`Products` to prevent client-side tampering

---

### 📦 Inventory Management
| Component | File |
|---|---|
| Inventory List | [InventoryList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/InventoryList.cshtml) |
| Inventory Form | [InventoryForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/InventoryForm.cshtml) |
| Product Opening Stock | [ProductOpening.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ProductOpening.cshtml) |
| Batch & Expiry Management | [Batches.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/Batches.cshtml) |
| Stock Adjustments | [AdjustmentList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/AdjustmentList.cshtml) |

**Key Features**:
- Multi-location inventory tracking (`Inventory` table: ProductId + LocationId)
- `StockMovements` log for every IN/OUT event with reference number
- Batch Management: receive batches with expiry dates, QC checks, auto-FEFO deduction on sale
- Opening stock wizard to initialise stock levels on system go-live

---

### 🔁 Warehouse Transfers
| Component | File |
|---|---|
| Transfer List | [TransferList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/TransferList.cshtml) |
| Transfer Form | [TransferForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/TransferForm.cshtml) |

Transfers move stock between locations, creating `StockMovement` OUT from source and IN to destination.

---

### 🏭 Production / Assembly
| Component | File |
|---|---|
| Production List | [ProductionList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ProductionList.cshtml) |
| Production Form | [ProductionForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ProductionForm.cshtml) |

Uses Bill of Materials (BOM) to consume raw ingredient stock and produce finished goods.

---

### ↩️ Sales Returns
| Component | File |
|---|---|
| Return List | [ReturnList.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ReturnList.cshtml) |
| Return Form | [ReturnForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ReturnForm.cshtml) |

Returns reverse inventory (stock moved back IN), and auto-post reversal voucher entries:
- Dr Inventory / Cr COGS (COGS reversal)
- Reverse revenue JV

---

### 💸 Expense Management
| Component | File |
|---|---|
| Expense Form | [ExpenseForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ExpenseForm.cshtml) |
| Controller | `SaveExpense()` in [InventoryController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/InventoryController.cs) |

See detailed change history in the **[Changes & Bug Fixes](#-changes--bug-fixes)** section below.

---

### 📋 Purchase Orders & Invoicing
| Component | File |
|---|---|
| Purchase Order List | [PurchaseOrder.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/PurchaseOrder/PurchaseOrder.cshtml) |
| Purchase Order Form | [PurchaseOrderForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/PurchaseOrder/PurchaseOrderForm.cshtml) |
| Purchase Invoices | [PurchaseInvoice](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/PurchaseInvoice/) |

**Features**:
- Multi-line item POs with quantity/unit price
- GRN (Goods Receipt Note) flow to book stock receipt
- Purchase Invoice creation posts:
  - Dr Inventory / Cr Accounts Payable (AP) — JV voucher
  - Sub-ledger entry written to `AccountLedgers` with `AP-S-{SupplierCode}` as account number

---

### 📒 Accounting — Chart of Accounts & Vouchers
| Component | File |
|---|---|
| Account Index (COA) | [Account/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Account/Index.cshtml) |
| Account Setup (Default Key Mapping) | [Account/Setup.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Account/Setup.cshtml) |
| Voucher List | [Voucher/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Voucher/Index.cshtml) |
| Voucher Form | [Voucher/Form.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Voucher/Form.cshtml) |
| Account Ledger Report | [AccountReports/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/AccountReports/Index.cshtml) |

**Account Setup Keys** (configured at `/Account/Setup`):
| Key | Default Account Code | Purpose |
|---|---|---|
| `Sales` | `INC-SAL-001` | Credit side of sales entries |
| `Receivable` | `CU-001` | Debit side of sales (customer AR) |
| `COGS` | `EXP-COG-001` | Debit side of cost of goods sold |
| `Inventory` | `AST-INV-001` | Credit side of COGS / stock entries |
| `Payable` | `LIA-AP-001` | Credit side of purchase invoices |
| `Cash` | *(configured)* | Credit side of cash expense payments |
| `Bank` | *(configured)* | Credit side of bank expense payments |
| `Expense` | `EXP-MIS-001` | Debit side of expense postings |

**BaseController.cs** provides shared services:
- `AutoPostVoucherAsync()` — creates Voucher + VoucherLines + GeneralLedger rows atomically
- `PostToSubLedgerAsync()` — routes to `AccountLedgers` for customers (`AR-C-`), suppliers (`AP-S-`), expenses (`EXP-`)
- `PostCOGSForSaleAsync()` — Dr COGS / Cr Inventory per sale
- `PostCOGSForReturnAsync()` — reversal of COGS on return
- `AutoPostReversalVoucherAsync()` — swaps Dr↔Cr to generate a reversal JV

---

### 👥 HR & Payroll
| Screen | File |
|---|---|
| HR Dashboard | [HR/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/Index.cshtml) |
| Employee List | [HR/Employees.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/Employees.cshtml) |
| Employee Form | [HR/EmployeeForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/EmployeeForm.cshtml) |
| Attendance | [HR/Attendance.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/Attendance.cshtml) |
| Biometric Attendance | [HR/BiometricAttendance.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/BiometricAttendance.cshtml) |
| Payroll | [HR/Payroll.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/Payroll.cshtml) |
| Shifts | [HR/Shifts.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/HR/Shifts.cshtml) |

**Controller**: [HRController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/HRController.cs)

---

### 🎁 Loyalty Programme
| Component | File |
|---|---|
| Loyalty Setup Index | [LoyaltySetup/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/LoyaltySetup/Index.cshtml) |
| Loyalty Programme Form | [LoyaltySetup/ProgramForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/LoyaltySetup/ProgramForm.cshtml) |
| Loyalty Type Form | [LoyaltySetup/TypeForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/LoyaltySetup/TypeForm.cshtml) |

**Controller**: [LoyaltySetupController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/LoyaltySetupController.cs)

- Loyalty programmes activate based on date ranges
- Points per rupee spent (configurable ratio)
- POS terminal shows redeemable points for identified customers and deducts redemption from total

---

### 📊 Reporting
| Report | Location |
|---|---|
| Inventory Reports | [InventoryReports/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/InventoryReports/Index.cshtml) |
| Sales & Purchase Reports | [SalesPurchaseReports](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/SalesPurchaseReports/) |
| Account Ledger Report | [AccountReports/Index.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/AccountReports/Index.cshtml) |
| Reports Hub | [ReportsHub](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/ReportsHub/) |
| RDLC Report Files | `RT_Solution/Reports/` — `.rdlc` schemas for SSRS-style reports (e.g., `MonthlySalesDetail.rdlc`) |

---

### 🔑 Role-Based Access Control
| Component | File |
|---|---|
| Role API Controller | [RoleApiController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/RoleApiController.cs) |
| Menu/Permission Service | Registered in `IUnitOfWork` → `MenuService` |
| BaseController filter | `OnActionExecutionAsync()` — populates `ViewData["CanAdd"]`, `ViewData["CanEdit"]`, `ViewData["CanView"]`, `ViewData["CanDelete"]` before every view renders |

Sidebar menu items are **dynamically loaded** per user from the `Menus` and `RoleMenus` tables at layout render time.

---

### ⚙️ Background Jobs
| Component | File |
|---|---|
| Jobs Dashboard | [Jobs](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Jobs/) |
| Controller | [JobsController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/JobsController.cs) |

---

## 📊 Database Schema History (EF Core Migrations)

All migrations are in `DataBaseLayer/Migrations/`.

| Migration | Date | What It Added |
|---|---|---|
| `AddLoyaltyTypes` | 2026-05-29 | `LoyaltyTypes` table, loyalty-related columns on `Sales` and `Transactions` tables |
| `AddBackgroundJobs` | 2026-05-29 | `BackgroundJobs` and `BackgroundJobLogs` tables |
| `AddSortOrderToBackgroundJobs` | 2026-05-31 | `SortOrder` column on `BackgroundJobs` |
| `AddCalculateLoyaltyPointsStoredProcedure` | 2026-05-31 | SQL stored procedure for loyalty point calculation |
| `AddCustomerGroups` | 2026-05-31 | `CustomerGroups` table; `CustomerGroupId` FK on `Customers` |
| `AddCustomerGroupToLoyaltyProgram` | 2026-05-31 | `CustomerGroupId` FK on `LoyaltyPrograms` to restrict programmes by customer segment |
| `AddCashierShifts` | 2026-06-15 | `CashierShifts` table for POS day-open/close shift management |

---

## 🗂️ Data Model Summary (75 Entity Models)

<details>
<summary>Click to expand — full model list</summary>

| Model | Description |
|---|---|
| `AccountLedger` | Sub-ledger entries for AR/AP/Expense accounts |
| `AccountSetup` | Default account key→ChartOfAccount mappings |
| `Attendance` | Employee attendance log |
| `AuditLog` | System-wide audit trail for all CUD operations |
| `BackgroundJob` / `BackgroundJobLog` | Scheduled background task definitions and execution logs |
| `BatchAllocation` | Links sale detail lines to specific product batches (FEFO) |
| `BatchExpiryAlert` | Alerts for batches nearing expiry |
| `BatchInventory` | Quantity available per batch per location |
| `BatchQualityControl` | QC inspection records for received batches |
| `BatchTransferLog` | Batch movements during warehouse transfers |
| `BillOfMaterial` | BOM component definitions (product → ingredient + qty) |
| `CashierShift` | POS shift records (opening/closing cash, expected cash, timestamps) |
| `Category` / `SubCategory` | Product classification hierarchy |
| `ChartOfAccount` | Full Chart of Accounts tree (Assets, Liabilities, Equity, Revenue, Expense) |
| `Company` / `Shop` | Multi-entity, multi-branch structure |
| `Customer` / `CustomerAddress` / `CustomerGroup` | Customer master with segmentation |
| `CycleCount` / `CycleCountDetail` | Stocktake/inventory counting records |
| `Employee` / `EmployeeFingerprint` / `EmployeeShift` | HR employee data |
| `GeneralLedger` | Primary double-entry GL entries |
| `GoodsReceiptNote` / `GrnDetail` | Purchase goods receipts |
| `Inventory` | Available + total quantity per product per location |
| `Invoice` | General invoice entity |
| `Location` | Warehouse/branch inventory locations |
| `LoyaltyPoint` / `LoyaltyProgram` / `LoyaltyType` | Loyalty programme definitions and transaction records |
| `Menu` / `RoleMenu` | Navigation menu items and role access control |
| `Payment` | Payment records |
| `Payroll` | Monthly payroll runs per employee |
| `Postransaction` / `PostransactionDetail` | POS transaction records |
| `PricingTemplate` | Per-product, per-variant cost/selling price overrides |
| `Product` / `ProductBatch` / `ProductVariant` | Core product master with batch and variant support |
| `ProductionEntry` | Production/assembly job records |
| `Promotion` | Price promotions configuration |
| `PurchaseInvoice` / `PurchaseInvoiceDetail` | Supplier invoices and line items |
| `PurchaseOrder` / `PurchaseOrderDetail` | Purchase orders and line items |
| `Quotation` / `QuotationDetail` | Customer quotations |
| `ReportCatalog` | Registered RDLC report metadata |
| `Return` / `ReturnDetail` | Sales return records |
| `Role` | User role definitions |
| `Sale` / `SaleDetail` | Sales transaction header and line items |
| `StockAdjustment` / `StockAdjustmentDetail` | Manual stock adjustments |
| `StockMovement` | Audit trail of every stock IN/OUT event |
| `StockTransfer` / `StockTransferDetail` | Warehouse-to-warehouse transfers |
| `Supplier` | Supplier master (auto-linked to GL account) |
| `SystemSetting` | Application-wide key-value settings |
| `Transaction` / `TransactionDetail` | Generic financial transaction records |
| `UnitOfMeasure` / `UnitOfMeasureConversion` | Measurement units and conversion factors |
| `User` / `UserPermissions` | System users and computed permission objects |
| `Voucher` / `VoucherLine` | Double-entry accounting journal vouchers |

</details>

---

## 🔧 Changes & Bug Fixes

---

### ✏️ Change 1 — Expense Form Redesign & Sub-Ledger Integration
**Date**: June 2026  
**Request**: Prevent cashiers from selecting raw GL accounts on the Expense form. Automate the accounting from Expense Type + Payment Method.

#### What Changed

**[AccountController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/AccountController.cs)**
- Added `"Expense"`, `"Cash"`, `"Bank"` to the `defaultKeys` array inside `Setup()` action.
- Account IDs are now resolved dynamically via `ChartOfAccounts.AccountCode` lookup instead of hardcoded integer IDs.
- On first visit to `/Account/Setup`, missing keys are auto-inserted using `AccountSetup` records pointing to the correct accounts.

**[Setup.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Account/Setup.cshtml)**
- Updated `displayName`, `description`, and `icon` switch-case expressions in the view to render human-friendly rows for all 9 mapping keys including `Expense`, `Cash`, `Bank`, `COGS`, and `Payable`.

**[BaseController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/BaseController.cs) — `PostToSubLedgerAsync()`**
- Added parsing of a **colon-delimited suffix** from the voucher reference:
  ```
  Reference: "EXP-20260609-0001:EXP-UTI-001"
             └── voucher ref ──┘└── sub-ledger account code ──┘
  ```
- When reference starts with `EXP-` and contains a suffix, writes an `AccountLedger` row with `AccountNumber = "EXP-UTI-001"` (the specific expense category code) enabling per-category expense tracking in ledger reports.

**[InventoryController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/InventoryController.cs)**

*`ExpenseSaveDto` DTO updated:*
- ❌ Removed: `PaymentAccountId` (user no longer selects payment account)
- ✅ Added: `InvoiceNo` (optional invoice/receipt number)
- ✅ Added: `PaymentMethod` (`"Cash"` or `"Bank"`)

*`ExpenseForm()` GET updated:*
- Removed `ViewBag.PaymentAccounts` population (dropdown no longer needed)
- Sets default `PaymentMethod = "Cash"` in ViewBag

*`SaveExpense()` POST updated:*
1. Resolves debit account: `AccountSetup["Expense"]` → `GetAccountCodeFromSetupAsync("Expense", "EXP-MIS-001")`
2. Resolves credit account: `AccountSetup["Cash"]` or `AccountSetup["Bank"]` based on `model.PaymentMethod`
3. Builds voucher reference with sub-ledger suffix: `"EXP-{date}-{seq}:{expenseTypeAccountCode}"`
4. Calls `AutoPostVoucherAsync("EXP", reference, narration, lines, userId)` for double-entry posting
5. Narration includes Invoice No if provided: `"Expense: [Type] | Invoice: [InvoiceNo] | [Description]"`

**[ExpenseForm.cshtml](file:///d:/My%20Project/RT_Solution/RT_Solution/Views/Inventory/ExpenseForm.cshtml)**

Completely redesigned layout:
| Field | Input Type | Notes |
|---|---|---|
| Date of Expense | `<input type="date">` | Pre-filled with today's date |
| Invoice / Receipt No | `<input type="text">` | Optional |
| Expense Type / Category | `<select>` | Populated from active `ChartOfAccounts` where type = Expense |
| Amount Spent | `<input type="number">` | With `Rs.` currency prefix |
| Payment Method | Interactive card selector | Cash (default) or Bank — clickable cards with icons + transition animation |
| Explanation / Remarks | `<textarea>` | Free text description |

- Removed `ExpenseAccountId` debit account dropdown
- Removed `PaymentAccountId` credit account dropdown
- AJAX payload updated to send: `{ ExpenseAccountId, Amount, Description, ExpenseDate, InvoiceNo, PaymentMethod }`

**[AccountReportsController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/AccountReportsController.cs) — `GetAccountLedgerNumbers()`**
- Updated to look up `ChartOfAccounts` for ledger account numbers not matching `AP-S-` or `AR-C-` patterns
- Expense codes now display as: `EXP-UTI-001 - Utility Bills (Expense)` in the Account Ledger filter dropdown

**[UnitTestingController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/UnitTestingController.cs) — `RecreateSystemAccounts()`**
- Added `Expense` key → `EXP-MIS-001` to the MERGE SQL statement so the mapping survives database resets

#### Accounting Flow Diagram

```
User selects:  Expense Type = "Utility Bills (EXP-UTI-001)"
               Payment Method = "Cash"
               Amount = Rs. 5,000

Posted Voucher:
  Dr  EXP-MIS-001  (Expense account from setup)  Rs. 5,000
  Cr  CASH-001     (Cash account from setup)      Rs. 5,000

Sub-Ledger Entry (AccountLedgers):
  AccountNumber = "EXP-UTI-001"
  Debit = Rs. 5,000
  ReferenceNumber = "EXP-20260609-0001"
```

#### Verification
| Check | Result |
|---|---|
| `dotnet build` | ✅ 0 errors |
| Account Setup keys | `Expense`, `Cash`, `Bank` auto-created on `/Account/Setup` |
| Voucher posting | Dr Expense account / Cr Cash or Bank (correct per setup) |
| Sub-ledger entry | Written with the specific Expense Type's account code |
| Ledger report dropdown | Expense codes resolve to friendly names |

---

### 🐛 Bug Fix 1 — Database Reset Foreign Key Constraint Violation
**Date**: June 2026  
**Reported from**: `/Definition/Settings` → "Format System" button → `ResetDatabase` action

#### Root Cause
```
❌ SQL Server Error: "The DELETE statement conflicted with the REFERENCE constraint"
```
Two reasons:
1. `NOCHECK CONSTRAINT ALL` — disables FK checks for `INSERT`/`UPDATE` only. **`DELETE` operations still enforce foreign key constraints** in SQL Server.
2. Tables were being deleted in alphabetical/arbitrary order rather than dependency (child-first) order, causing FK violations (e.g., deleting `Customers` before `Sales` fails because `Sales.CustomerId` references `Customers`).

#### Fix Applied
**Files changed**:
- [DefinitionController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/DefinitionController.cs) — `ResetDatabase()` action (lines ~1070–1270)
- [UnitTestingController.cs](file:///d:/My%20Project/RT_Solution/RT_Solution/Controllers/UnitTestingController.cs) — `FormatDb()` action (lines ~128–236)

**Mechanism — 6-Step Dynamic SQL Approach**:

```sql
-- Step 1: Dynamic schema scan
SELECT fk.name, tp.name AS ParentTable, tr.name AS RefTable,
       fkc.constraint_column_id, cp.name AS ParentCol, cr.name AS RefCol,
       fk.delete_referential_action_desc, fk.update_referential_action_desc
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
JOIN sys.tables tp ON fk.parent_object_id = tp.object_id
JOIN sys.tables tr ON fk.referenced_object_id = tr.object_id
JOIN sys.columns cp ON fkc.parent_object_id = cp.object_id AND fkc.parent_column_id = cp.column_id
JOIN sys.columns cr ON fkc.referenced_object_id = cr.object_id AND fkc.referenced_column_id = cr.column_id
```

```sql
-- Step 2: Drop all FK constraints dynamically
ALTER TABLE [dbo].[Sales] DROP CONSTRAINT [FK_Sales_Customers]
-- (repeated for every FK found)

-- Step 3: Delete all data + reseed identities
DELETE FROM [dbo].[SaleDetails]; DELETE FROM [dbo].[Sales]; ...
DBCC CHECKIDENT ('[Sales]', RESEED, 0);

-- Step 4: Seed required default lookups
INSERT INTO CustomerGroups (GroupName, ...) VALUES ('Walk-in', ...), ('Foodpanda', ...), ('Online Delivery', ...);

-- Step 5: Recreate all FK constraints (preserving CASCADE rules)
ALTER TABLE [dbo].[Sales] ADD CONSTRAINT [FK_Sales_Customers]
    FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId])
    ON DELETE SET NULL ON UPDATE NO ACTION;

-- Step 6: All of the above wrapped in:
BEGIN TRY
    BEGIN TRANSACTION
    -- ... all steps ...
    COMMIT TRANSACTION
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION
    -- re-raise error
END CATCH
```

#### Verification
| Check | Result |
|---|---|
| `dotnet build` | ✅ 0 errors |
| Format System via UI | ✅ Completes without FK errors |
| Data cleared | ✅ All transactional tables cleared, identities reseeded |
| Default data restored | ✅ Customer groups re-inserted |
| FK constraints intact | ✅ All constraints recreated with original cascade rules |

---

### 🗄️ Migration 1 — AddCashierShifts
**Date**: 2026-06-15  
**Migration File**: [20260615101419_AddCashierShifts.cs](file:///d:/My%20Project/RT_Solution/DataBaseLayer/Migrations/20260615101419_AddCashierShifts.cs)

Created new table `CashierShifts` for POS shift management:

```sql
CREATE TABLE CashierShifts (
    ShiftId       INT IDENTITY(1,1) PRIMARY KEY,
    CashierId     INT NOT NULL,           -- FK → Users.UserId
    OpenTime      DATETIME2 NOT NULL,
    CloseTime     DATETIME2 NULL,
    OpeningCash   DECIMAL(18,2) NOT NULL,
    ClosingCash   DECIMAL(18,2) NULL,
    ExpectedCash  DECIMAL(18,2) NULL,
    Status        NVARCHAR(20) DEFAULT 'Open',  -- 'Open' | 'Closed'
    Remarks       NVARCHAR(500) NULL,
    CompanyId     INT NULL,               -- FK → Companies.CompanyId
    ShopId        INT NULL                -- FK → Shops.ShopId
)
```

**Foreign Keys created**:
- `FK_CashierShifts_Users` — `CashierId → Users.UserId`
- `FK_CashierShifts_Companies` — `CompanyId → Companies.CompanyId`
- `FK_CashierShifts_Shops` — `ShopId → Shops.ShopId`

**Indexes created**: `IX_CashierShifts_CashierId`, `IX_CashierShifts_CompanyId`, `IX_CashierShifts_ShopId`

**Code-side additions** (same commit):
- Model: [CashierShift.cs](file:///d:/My%20Project/RT_Solution/DataBaseLayer/Models/CashierShift.cs)
- DbSet: `CashierShifts` registered in [RetailDbContext.cs](file:///d:/My%20Project/RT_Solution/DataBaseLayer/Models/RetailDbContext.cs)
- Repository: `IRepository<CashierShift> CashierShifts` added to [IUnitOfWork.cs](file:///d:/My%20Project/RT_Solution/ImplementationLayer/UnitOfWork/IUnitOfWork.cs) and [UnitOfWork.cs](file:///d:/My%20Project/RT_Solution/ImplementationLayer/UnitOfWork/UnitOfWork.cs)

---

## 📝 Documentation Files

| File | Path | Description |
|---|---|---|
| `README.md` | [Root](file:///d:/My%20Project/RT_Solution/README.md) | Architecture overview, tech stack, project structure, getting started guide |
| `CHANGELOG.md` | [Root](file:///d:/My%20Project/RT_Solution/CHANGELOG.md) | This file — full project history |
| `AGENTS.md` | [RT_Solution/](file:///d:/My%20Project/RT_Solution/RT_Solution/AGENTS.md) | AI subagent roster (Architect, Backend, Frontend, Database, QA) |

---

## 🔮 Planned (Pending Implementation)

### Cashier Shift Management — Day Open/Close System
**Status**: 🟡 Planning approved, implementation pending

**Scope**:
1. Cashiers must open a shift (`OpenShift` POST) with an opening cash float before any sales can be processed on the POS terminal.
2. `UpsertSale` server-side validation: reject checkouts if the cashier has no active open shift.
3. `SalesForm.cshtml`: show a full-screen glassmorphism blocking overlay if no active shift exists, with a CTA button to open the Sales Dashboard.
4. New `SalesDashboard.cshtml` view:
   - **Shift Closed state**: form to enter opening cash and open shift
   - **Shift Open state**: live metrics (cashier, open time, opening cash, cash sales total, expected closing cash) + form to enter actual closing cash
   - Historical shift log table
5. `CloseShift` POST: validates that entered closing cash equals system-calculated expected cash (`OpeningCash + Sum of Paid_Cash sales during shift`). Blocks closure on mismatch.
6. Menu link added to `adminlayout.cshtml` sidebar under **INVENTORY QUICK ACCESS**.

**Database**: `CashierShifts` table already created (see Migration above ↑).
