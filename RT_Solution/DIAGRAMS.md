# RT_Solution — System Diagrams

> All diagrams are written in [Mermaid](https://mermaid.js.org/) and render natively inside **Obsidian**.  
> Use `Ctrl + Click` on any file link to jump to the source.

---

## 1. System Architecture

```mermaid
graph TB
    subgraph CLIENT["🌐 Client (Browser)"]
        B1[HTML / CSS / JS]
        B2[jQuery + AdminLTE 3]
        B3[AJAX Calls]
    end

    subgraph WEB["🖥️ RT_Solution — ASP.NET Core 8.0 MVC"]
        direction TB
        subgraph MIDDLEWARE["Middleware Pipeline"]
            M1[UseSession]
            M2[UseRouting]
            M3[UseAuthorization]
        end

        subgraph CONTROLLERS["Controllers"]
            C1[LoginController]
            C2[InventoryController]
            C3[DefinitionController]
            C4[AccountController]
            C5[HRController]
            C6[VoucherController]
            C7[AccountReportsController]
            C8[PurchaseOrderController]
            C9[LoyaltySetupController]
            C10[BaseController\n— AutoPostVoucherAsync\n— PostToSubLedgerAsync\n— PostCOGSForSaleAsync]
        end

        subgraph VIEWS["Razor Views"]
            V1[SalesForm.cshtml — POS Terminal]
            V2[ExpenseForm.cshtml]
            V3[ProductForm.cshtml]
            V4[Settings.cshtml]
            V5[PurchaseOrderForm.cshtml]
            V6[Voucher Form & List]
            V7[adminlayout.cshtml — Sidebar]
        end

        subgraph JOBS["Background Jobs"]
            J1[Coravel Scheduler]
            J2[JobDispatcherInvocable]
        end
    end

    subgraph IMPL["⚙️ ImplementationLayer"]
        direction TB
        UOW[IUnitOfWork / UnitOfWork]
        REPO[Generic Repository&lt;T&gt;]
        SREPO[Specialised Repositories\nIProductRepository\nISaleRepository\nICustomerRepository\nIInventoryRepository\netc.]
        MENU[IMenuService\n— GetUserPermissionsByUsernameAsync\n— GetUserMenusByUsernameAsync]
    end

    subgraph DB["🗄️ DataBaseLayer"]
        direction TB
        CTX[RetailDbContext\n— EF Core DbContext]
        MODELS["Entity Models (75 models)\nSale, Product, Voucher,\nCashierShift, Employee, etc."]
        MIG[EF Core Migrations]
    end

    subgraph SQL["💾 SQL Server — RetailManagementDB"]
        T1[(Sales)]
        T2[(Products)]
        T3[(Vouchers + GeneralLedger)]
        T4[(CashierShifts)]
        T5[(AccountLedgers)]
        T6[(Users + Menus)]
    end

    CLIENT -->|HTTP Request| WEB
    WEB -->|Response + Razor HTML| CLIENT
    CONTROLLERS --> C10
    CONTROLLERS --> UOW
    C10 --> UOW
    UOW --> REPO
    UOW --> SREPO
    UOW --> MENU
    REPO --> CTX
    SREPO --> CTX
    MENU --> CTX
    CTX --> SQL
    MODELS -.->|Defines schema| CTX
    MIG -.->|Versioned schema changes| SQL
    J1 --> J2
    J2 --> UOW
```

---

## 2. Database ER Diagram

```mermaid
erDiagram
    USERS {
        int UserId PK
        string Username
        string PasswordHash
        string Role
        int RoleId FK
        int CompanyId FK
        int ShopId FK
    }

    ROLES {
        int RoleId PK
        string RoleName
    }

    MENUS {
        int MenuId PK
        string MenuName
        string ControllerName
        string ActionName
        int ParentMenuId FK
        int DisplayOrder
    }

    ROLE_MENUS {
        int RoleMenuId PK
        int RoleId FK
        int MenuId FK
        bool CanView
        bool CanAdd
        bool CanEdit
        bool CanDelete
    }

    COMPANIES {
        int CompanyId PK
        string CompanyName
    }

    SHOPS {
        int ShopId PK
        string ShopName
        int CompanyId FK
    }

    CUSTOMERS {
        int CustomerId PK
        string CustomerCode
        string CustomerName
        int CustomerGroupId FK
    }

    CUSTOMER_GROUPS {
        int GroupId PK
        string GroupName
    }

    PRODUCTS {
        int ProductId PK
        string ProductCode
        string ProductName
        string ProductType
        decimal CostPrice
        decimal SellingPrice
        bool TrackBatches
        int CategoryId FK
    }

    PRICING_TEMPLATES {
        int TemplateId PK
        int ProductId FK
        int VariantId FK
        decimal CostPrice
        decimal SellingPrice
    }

    INVENTORY {
        int InventoryId PK
        int ProductId FK
        int LocationId FK
        decimal AvailableQuantity
        decimal TotalQuantity
    }

    LOCATIONS {
        int LocationId PK
        string LocationName
    }

    PRODUCT_BATCHES {
        int BatchId PK
        int ProductId FK
        string BatchNumber
        datetime ExpiryDate
        string Status
    }

    BATCH_INVENTORY {
        int BatchInventoryId PK
        int BatchId FK
        int LocationId FK
        decimal AvailableQuantity
    }

    SALES {
        int SaleId PK
        string SaleNumber
        int CustomerId FK
        int LocationId FK
        int CreatedBy FK
        datetime SaleDate
        decimal TotalAmount
        string PaymentStatus
        string Status
        int CompanyId FK
        int ShopId FK
    }

    SALE_DETAILS {
        int DetailId PK
        int SaleId FK
        int ProductId FK
        decimal Quantity
        decimal UnitPrice
        decimal LineTotal
    }

    BATCH_ALLOCATIONS {
        int AllocationId PK
        int SaleDetailId FK
        int BatchId FK
        decimal AllocatedQuantity
        string Status
    }

    CASHIER_SHIFTS {
        int ShiftId PK
        int CashierId FK
        datetime OpenTime
        datetime CloseTime
        decimal OpeningCash
        decimal ClosingCash
        decimal ExpectedCash
        string Status
        int CompanyId FK
        int ShopId FK
    }

    SUPPLIERS {
        int SupplierId PK
        string SupplierCode
        string SupplierName
        int AccountId FK
    }

    PURCHASE_ORDERS {
        int OrderId PK
        string OrderNumber
        int SupplierId FK
        datetime OrderDate
        string Status
    }

    PURCHASE_INVOICES {
        int InvoiceId PK
        string InvoiceNumber
        int SupplierId FK
        decimal TotalAmount
        int CompanyId FK
        int ShopId FK
    }

    CHART_OF_ACCOUNTS {
        int AccountId PK
        string AccountCode
        string AccountName
        string AccountType
    }

    ACCOUNT_SETUP {
        int SetupId PK
        string AccountKey
        int AccountId FK
    }

    VOUCHERS {
        int VoucherId PK
        string VoucherType
        string VoucherNumber
        string Reference
        decimal TotalDebit
        decimal TotalCredit
        string Status
        int CreatedBy FK
    }

    VOUCHER_LINES {
        int LineId PK
        int VoucherId FK
        int AccountId FK
        decimal Debit
        decimal Credit
    }

    GENERAL_LEDGER {
        int LedgerId PK
        int AccountId FK
        datetime TransactionDate
        string ReferenceNumber
        decimal Debit
        decimal Credit
        int CreatedBy FK
    }

    ACCOUNT_LEDGERS {
        int LedgerId PK
        string AccountNumber
        datetime TransactionDate
        string ReferenceNumber
        decimal Debit
        decimal Credit
        int CompanyId FK
        int ShopId FK
    }

    EMPLOYEES {
        int EmployeeId PK
        string FirstName
        string LastName
        string Department
        decimal Salary
    }

    PAYROLL {
        int PayrollId PK
        int EmployeeId FK
        int Month
        int Year
        decimal NetSalary
        string PaymentStatus
    }

    LOYALTY_PROGRAMS {
        int ProgramId PK
        string ProgramName
        decimal PointsPerRupee
        bool IsActive
        int CustomerGroupId FK
    }

    LOYALTY_POINTS {
        int PointId PK
        int CustomerId FK
        int OrderId FK
        decimal PointsEarned
        decimal PointsRedeemed
        string TransactionType
    }

    AUDIT_LOGS {
        int LogId PK
        int UserId FK
        string Action
        string TableName
        int RecordId
        datetime CreatedAt
    }

    BILL_OF_MATERIALS {
        int BomId PK
        int ProductId FK
        int ComponentId FK
        decimal Quantity
    }

    STOCK_MOVEMENTS {
        int MovementId PK
        int ProductId FK
        int LocationId FK
        string MovementType
        decimal Quantity
        string ReferenceNumber
        int CreatedBy FK
    }

    %% Relationships
    USERS ||--o{ SALES : "CreatedBy"
    USERS ||--o{ CASHIER_SHIFTS : "CashierId"
    USERS ||--o{ VOUCHERS : "CreatedBy"
    USERS ||--o{ AUDIT_LOGS : "UserId"
    ROLES ||--o{ USERS : "RoleId"
    ROLES ||--o{ ROLE_MENUS : "RoleId"
    MENUS ||--o{ ROLE_MENUS : "MenuId"
    MENUS ||--o{ MENUS : "ParentMenuId"
    COMPANIES ||--o{ SHOPS : "CompanyId"
    COMPANIES ||--o{ SALES : "CompanyId"
    SHOPS ||--o{ SALES : "ShopId"
    CUSTOMERS ||--o{ SALES : "CustomerId"
    CUSTOMERS ||--o{ LOYALTY_POINTS : "CustomerId"
    CUSTOMER_GROUPS ||--o{ CUSTOMERS : "CustomerGroupId"
    CUSTOMER_GROUPS ||--o{ LOYALTY_PROGRAMS : "CustomerGroupId"
    PRODUCTS ||--o{ SALE_DETAILS : "ProductId"
    PRODUCTS ||--o{ INVENTORY : "ProductId"
    PRODUCTS ||--o{ PRODUCT_BATCHES : "ProductId"
    PRODUCTS ||--o{ PRICING_TEMPLATES : "ProductId"
    PRODUCTS ||--o{ BILL_OF_MATERIALS : "ProductId"
    PRODUCTS ||--o{ STOCK_MOVEMENTS : "ProductId"
    LOCATIONS ||--o{ INVENTORY : "LocationId"
    LOCATIONS ||--o{ BATCH_INVENTORY : "LocationId"
    LOCATIONS ||--o{ SALES : "LocationId"
    LOCATIONS ||--o{ STOCK_MOVEMENTS : "LocationId"
    SALES ||--o{ SALE_DETAILS : "SaleId"
    SALES ||--o{ LOYALTY_POINTS : "OrderId"
    SALE_DETAILS ||--o{ BATCH_ALLOCATIONS : "SaleDetailId"
    PRODUCT_BATCHES ||--o{ BATCH_INVENTORY : "BatchId"
    PRODUCT_BATCHES ||--o{ BATCH_ALLOCATIONS : "BatchId"
    SUPPLIERS ||--o{ PURCHASE_ORDERS : "SupplierId"
    SUPPLIERS ||--o{ PURCHASE_INVOICES : "SupplierId"
    CHART_OF_ACCOUNTS ||--o{ VOUCHER_LINES : "AccountId"
    CHART_OF_ACCOUNTS ||--o{ GENERAL_LEDGER : "AccountId"
    CHART_OF_ACCOUNTS ||--o{ ACCOUNT_SETUP : "AccountId"
    VOUCHERS ||--o{ VOUCHER_LINES : "VoucherId"
    EMPLOYEES ||--o{ PAYROLL : "EmployeeId"
    BILL_OF_MATERIALS }o--|| PRODUCTS : "ComponentId"
```

---

## 3. User Flow

```mermaid
flowchart TD
    START([🔒 User visits app]) --> LOGIN[Login Page\n/Login/Index]
    LOGIN -->|Invalid credentials| LOGIN
    LOGIN -->|Valid login| SESSION[Session created\nUserId, RoleId, CompanyId stored]
    SESSION --> DASH[Dashboard\n/Dashboard/Index]

    DASH --> MENU{Choose Module}

    MENU --> POS_FLOW
    MENU --> DEF_FLOW
    MENU --> ACC_FLOW
    MENU --> PUR_FLOW
    MENU --> HR_FLOW
    MENU --> RPT_FLOW

    subgraph POS_FLOW["🛒 POS / Sales Flow"]
        direction TB
        POS1[Sales Dashboard\n/Inventory/SalesDashboard]
        POS2{Shift Open?}
        POS3[Enter Opening Cash\nOpenShift POST]
        POS4[POS Terminal\n/Inventory/SalesForm]
        POS5[Search / scan product\nAdd to cart]
        POS6[Checkout Modal\nSelect Payment Method]
        POS7{Payment Type}
        POS8[Cash — enter tendered\nCalculate change]
        POS9[Card — confirm amount]
        POS10[Unpaid — credit sale]
        POS11[POST /Inventory/UpsertSale\nServer recalculates prices]
        POS12[Voucher auto-posted\nDr Receivable / Cr Sales\nDr COGS / Cr Inventory]
        POS13[Stock deducted\nBatch allocated FEFO]
        POS14[End of Day: Enter closing cash\nCloseShift POST]
        POS15{Actual = Expected?}
        POS16[✅ Shift Closed]
        POS17[❌ Mismatch — blocked]

        POS1 --> POS2
        POS2 -->|No| POS3
        POS3 --> POS4
        POS2 -->|Yes| POS4
        POS4 --> POS5
        POS5 --> POS6
        POS6 --> POS7
        POS7 -->|Cash| POS8
        POS7 -->|Card| POS9
        POS7 -->|Unpaid| POS10
        POS8 --> POS11
        POS9 --> POS11
        POS10 --> POS11
        POS11 --> POS12
        POS11 --> POS13
        POS12 --> POS14
        POS14 --> POS15
        POS15 -->|Match| POS16
        POS15 -->|Mismatch| POS17
        POS17 --> POS14
    end

    subgraph DEF_FLOW["⚙️ Definition / Master Data"]
        direction TB
        D1[Products / Categories\n/Definition/ProductList]
        D2[Suppliers\n/Definition/SupplierList]
        D3[Locations\n/Definition/LocationList]
        D4[BOM Setup\n/Definition/BOMList]
        D5[Pricing Templates\n/Definition/PricingTemplate]
        D6[System Settings\n/Definition/Settings]
    end

    subgraph ACC_FLOW["📒 Accounting Flow"]
        direction TB
        A1[Chart of Accounts\n/Account/Index]
        A2[Account Setup — Map keys\n/Account/Setup]
        A3[Record Expense\n/Inventory/ExpenseForm]
        A4[Select Expense Type + Payment Method]
        A5[POST SaveExpense\nResolve Expense + Cash or Bank account]
        A6[Voucher posted\nDr Expense / Cr Cash or Bank]
        A7[Sub-ledger entry\nAccountLedgers — EXP-xxx code]
        A8[View Manual Vouchers\n/Voucher/Index]
        A9[Account Ledger Report\n/AccountReports/Index]

        A3 --> A4 --> A5 --> A6 --> A7
    end

    subgraph PUR_FLOW["📋 Purchase Flow"]
        direction TB
        P1[Create Purchase Order\n/PurchaseOrder/PurchaseOrderForm]
        P2[Receive GRN\nStock added to Inventory]
        P3[Post Purchase Invoice\n/PurchaseInvoice]
        P4[Voucher: Dr Inventory / Cr AP]
        P5[Sub-ledger: AP-S- SupplierCode]

        P1 --> P2 --> P3 --> P4 --> P5
    end

    subgraph HR_FLOW["👥 HR & Payroll Flow"]
        direction TB
        H1[Manage Employees\n/HR/Employees]
        H2[Record Attendance\n/HR/Attendance]
        H3[Run Payroll\n/HR/Payroll]
        H4[Mark as Paid]

        H1 --> H2 --> H3 --> H4
    end

    subgraph RPT_FLOW["📊 Reports"]
        direction TB
        R1[Inventory Reports\n/InventoryReports/Index]
        R2[Sales Reports\n/SalesPurchaseReports]
        R3[Account Ledger\n/AccountReports/Index]
        R4[Reports Hub\n/ReportsHub]
    end

    LOGOUT([🔓 Logout\n/Login/Logout]) --> START
    DASH --> LOGOUT
```

---

## 4. API / Request Flow

```mermaid
sequenceDiagram
    actor User as 🧑 User (Browser)
    participant View as Razor View
    participant MW as Middleware Pipeline
    participant Filter as BaseController.OnActionExecutionAsync
    participant Controller as Action Method
    participant UOW as IUnitOfWork
    participant Repo as Repository&lt;T&gt;
    participant EF as RetailDbContext (EF Core)
    participant DB as SQL Server

    User->>View: HTTP GET request (e.g. /Inventory/SalesForm)
    View->>MW: Routed by MVC
    MW->>MW: UseSession — attach session state
    MW->>Filter: OnActionExecutionAsync fires
    Filter->>Filter: Read session "UserId"
    Filter->>UOW: MenuService.GetUserPermissionsByUsernameAsync(userId)
    UOW->>EF: Query Menus + RoleMenus
    EF->>DB: SELECT permissions
    DB-->>EF: Result rows
    EF-->>UOW: UserPermissions object
    UOW-->>Filter: CanView / CanAdd / CanEdit / CanDelete
    Filter->>Filter: Set ViewData["CanAdd"] etc.
    Filter->>Controller: await next() — call action
    Controller->>UOW: _unitOfWork.Sales.GetAllAsync()
    UOW->>Repo: FindAsync / GetAllAsync
    Repo->>EF: LINQ query
    EF->>DB: SELECT * FROM Sales WHERE ...
    DB-->>EF: Rows
    EF-->>Repo: Typed entity list
    Repo-->>UOW: IEnumerable&lt;Sale&gt;
    UOW-->>Controller: Data ready
    Controller-->>View: return View(model) with ViewBag data
    View-->>User: Rendered HTML page

    Note over User,DB: --- POST (e.g. Checkout / UpsertSale) ---

    User->>Controller: POST /Inventory/UpsertSale [JSON body]
    Controller->>Controller: Server-side price re-calculation\n(fetch PricingTemplates from DB)
    Controller->>UOW: BeginTransactionAsync()
    UOW->>EF: Begin SQL transaction
    Controller->>UOW: Sales.AddAsync(model)
    Controller->>UOW: SaveChangesAsync() — get SaleId
    Controller->>UOW: Inventories.Update() — deduct stock
    Controller->>UOW: StockMovements.AddAsync() — audit trail
    Controller->>Controller: AutoPostVoucherAsync()\n[from BaseController]
    Controller->>UOW: Vouchers.AddAsync()
    Controller->>UOW: VoucherLines.AddAsync() x2
    Controller->>UOW: GeneralLedgers.AddAsync() x2
    Controller->>Controller: PostToSubLedgerAsync()\nparse reference prefix
    Controller->>UOW: AccountLedgers.AddAsync()
    Controller->>UOW: AuditLogs.AddAsync()
    Controller->>UOW: SaveChangesAsync()
    Controller->>UOW: CommitTransactionAsync()
    UOW->>DB: COMMIT
    Controller-->>User: JSON { success: true, url: "/Inventory/SalesList" }
```

---

## 5. Expense Accounting Flow

```mermaid
sequenceDiagram
    actor Cashier as 👩 Cashier
    participant Form as ExpenseForm.cshtml
    participant IC as InventoryController.SaveExpense()
    participant AS as AccountSetup Table
    participant BC as BaseController.AutoPostVoucherAsync()
    participant SL as BaseController.PostToSubLedgerAsync()
    participant DB as SQL Server

    Cashier->>Form: Select: Expense Type=Utilities, Method=Cash, Amount=5000
    Form->>IC: POST /Inventory/SaveExpense {ExpenseAccountId, PaymentMethod, Amount, InvoiceNo}

    IC->>AS: GetAccountCodeFromSetupAsync("Expense") → "EXP-MIS-001"
    IC->>AS: GetAccountCodeFromSetupAsync("Cash") → "CASH-001"

    IC->>IC: Build reference = "EXP-20260609-0001:EXP-UTI-001"\n               └─ voucher ref ─┘└─ sub-ledger suffix ─┘

    IC->>BC: AutoPostVoucherAsync("EXP", reference, narration,\n  [Dr EXP-MIS-001 / Cr CASH-001], userId)

    BC->>DB: INSERT INTO Vouchers (VoucherNumber, Reference, ...)
    BC->>DB: INSERT INTO VoucherLines (AccountId=EXP-MIS-001, Debit=5000)
    BC->>DB: INSERT INTO VoucherLines (AccountId=CASH-001, Credit=5000)
    BC->>DB: INSERT INTO GeneralLedger x2

    BC->>SL: PostToSubLedgerAsync(reference="EXP-...:EXP-UTI-001", ...)
    SL->>SL: Detect EXP- prefix → extract sub-ledger code = "EXP-UTI-001"
    SL->>DB: INSERT INTO AccountLedgers (AccountNumber="EXP-UTI-001", Debit=5000)

    IC->>DB: INSERT INTO AuditLogs
    IC-->>Cashier: JSON { success: true, voucherNo: "EXP-202606-0001" }
```

---

## 6. Database Reset — Safe FK Drop/Recreate Flow

```mermaid
flowchart TD
    A([Admin clicks Format System\n/Definition/Settings]) --> B[POST ResetDatabase]
    B --> C[BEGIN TRY / BEGIN TRANSACTION]
    C --> D["Query sys.foreign_keys + sys.foreign_key_columns\nBuild DROP CONSTRAINT statements\nBuild ADD CONSTRAINT statements\n(preserving CASCADE rules)"]
    D --> E["Execute DROP CONSTRAINT\nfor every FK in the database"]
    E --> F["DELETE all transactional data\nin dependency-safe order:\nSaleDetails → Sales\nVoucherLines → Vouchers\nGeneralLedger, AccountLedgers\nInventory, StockMovements\n...etc"]
    F --> G["DBCC CHECKIDENT RESEED = 0\nfor all identity columns"]
    G --> H["INSERT default seed data\nCustomerGroups: Walk-in, Foodpanda, Online Delivery\nAccountSetup keys restored"]
    H --> I["Execute ADD CONSTRAINT\nRecreate all original FK constraints\n(with correct ON DELETE / ON UPDATE rules)"]
    I --> J[COMMIT TRANSACTION]
    J --> K([✅ Database reset complete\nAll constraints intact])

    C --> ERR{Error?}
    E --> ERR
    F --> ERR
    G --> ERR
    H --> ERR
    I --> ERR
    ERR -->|Yes| ROLL[ROLLBACK TRANSACTION\nAll constraints + data restored]
    ROLL --> FAIL([❌ Error returned to admin\nDatabase unchanged])
```

---

## 7. Cashier Shift Lifecycle

```mermaid
stateDiagram-v2
    [*] --> NoPreviousShift : Cashier logs in

    NoPreviousShift --> ShiftOpen : OpenShift POST\n(openingCash entered)

    ShiftOpen --> ShiftOpen : UpsertSale accepted\n(sales recorded)
    ShiftOpen --> ShiftBlocked : UpsertSale blocked\nif shift not found

    ShiftOpen --> CloseAttempt : Cashier submits closing cash\n(CloseShift POST)

    CloseAttempt --> ShiftClosed : Actual == Expected\n(Opening Cash + Cash Sales)

    CloseAttempt --> ShiftOpen : Mismatch detected\nBlocked — cashier must recount

    ShiftClosed --> [*] : Logged to CashierShifts table\nStatus = Closed

    ShiftBlocked --> ShiftOpen : Redirect to SalesDashboard\nOpen shift first
```
