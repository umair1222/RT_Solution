# Retail Management Solution (RT_Solution)

A comprehensive, enterprise-grade Retail Management (ERP) and Point of Sale (POS) system built using the ASP.NET Core MVC framework, Entity Framework Core, and SQL Server. The application manages sales, inventory, batch tracking, purchasing, double-entry accounting (vouchers, general ledger, sub-ledgers), human resources/payroll, and dynamic role-based access control.

---

## 🏗️ Architecture & Design Patterns

The project follows a clean, layered architecture separating database definitions, implementation wrappers, and user interface layers:

```mermaid
graph TD
    UI[RT_Solution - MVC Web Project] -->|Depends on| IL[ImplementationLayer - Business Logic]
    IL -->|Depends on| DL[DataBaseLayer - EF Core & Models]
    DL -->|Interacts with| SQL[(MS SQL Server)]
```

### Key Subsystems:
1. **DataBaseLayer**:
   - Contains EF Core database models (`Sale`, `Product`, `Voucher`, `CashierShift`, `User`, etc.).
   - Holds the Entity Framework migrations and the principal `RetailDbContext`.
2. **ImplementationLayer**:
   - Implements the **Repository** and **Unit of Work** design patterns.
   - Core interface [IUnitOfWork.cs](file:///d:/My%20Project/RT_Solution/ImplementationLayer/UnitOfWork/IUnitOfWork.cs) exposes repositories for all main entities and coordinates atomic database transactions.
3. **RT_Solution (Presentation Layer)**:
   - Built on ASP.NET Core MVC.
   - Contains controllers handling routing, actions, and API request processing.
   - Uses Razor views styled with Bootstrap and the **AdminLTE 3** dashboard theme.
   - Handles security permissions at the action-filter level using session-based authentication.

---

## 🛠️ Technology Stack

- **Backend**: .NET 8.0, C#, ASP.NET Core MVC, Entity Framework Core (EF Core)
- **Database**: Microsoft SQL Server
- **Frontend**: HTML5, Vanilla CSS, JS/jQuery, Bootstrap 4, AdminLTE 3 (Dashboard layout)
- **Reporting**: RDLC Reports (`.rdlc` schemas integrated via Microsoft Reporting Services)
- **Libraries**:
  - Datatables (interactive tables)
  - SweetAlert (sleek dialog boxes)
  - Moment.js (date manipulation)
  - FontAwesome (modern icons)

---

## 🚀 Key Modules & Features

### 1. Point of Sale (POS) & Sales Management
- **Sales Terminal** (`SalesForm.cshtml`): POS terminal featuring instant search, barcode scanner integration, loyalty point redemptions, and local tax/discount calculations.
- **Cashier Shifts (Day Open/Close)**: cashiers must open a shift with an initial cash float before selling. Shifts can only be closed when actual drawer cash matches calculated expected cash (Opening cash + cash sales).
- **FEFO Batch Allocation**: Automated batch allocation based on Expiry Date (First-Expiry-First-Out) for stock checks during POS checkouts.

### 2. Inventory & Production Management
- **Batch & Expiry Management**: Detailed tracking of items by batch number and expiry dates with warning indicators.
- **Stock Movements & Openings**: Logs all `IN` and `OUT` transactions. Dedicated wizard for opening stock entry.
- **Warehouse Transfers**: Internal goods transfers between inventory locations with approval flows.
- **Production / Assembly**: Multi-component assembly forms based on BOM (Bill of Materials) setups.

### 3. Purchasing & Supplier Management
- **Purchase Orders (PO)**: Record and track items ordered from suppliers.
- **Goods Receipt Notes (GRN)**: Receive physical inventory and auto-update stock levels.
- **Purchase Invoices (PI)**: Logs financial obligations with suppliers, posting liabilities to sub-ledgers.

### 4. Accounting & General Ledgers
- **Chart of Accounts**: Tree structure for Asset, Liability, Equity, Revenue, and Expense codes.
- **Double-Entry Journal Postings**: Transactions (Sales, Expenses, Purchases) automatically write double-entry Voucher lines.
- **Sub-Ledger Posting**: Resolves customer receivable (`AR-C-`), supplier payable (`AP-S-`), and expense sub-categories (`EXP-`) to isolate individual balances in reports.
- **Account Setup**: Configuration mapping default keys (`Cash`, `Bank`, `Receivable`, `Payable`, `COGS`, `Expense`) to Chart of Account codes.

### 5. HR & Payroll
- **Employee Management**: Profiles, departments, and salaries.
- **Payroll System**: Monthly payroll runs generating salaries, tracking payment status ("Pending", "Paid"), and producing pay slips.

---

## 📂 Project Directory Structure

```text
RT_Solution/
├── DataBaseLayer/                     # Database schemas, migrations, and model files
│   ├── Migrations/                    # Entity Framework Core migrations
│   └── Models/                        # DbContext and C# entity definitions (Sale, Product, etc.)
├── ImplementationLayer/               # Repository and Unit of Work implementation
│   ├── Repository/                    # Generic and custom repository interfaces
│   └── UnitOfWork/                    # IUnitOfWork and UnitOfWork implementation
├── RT_Solution/                       # Web Presentation Layer (ASP.NET Core MVC)
│   ├── Controllers/                   # MVC controllers (Inventory, Accounting, Login, HR)
│   ├── Models/                        # Web/view-specific DTOs and models
│   ├── Views/                         # Razor views (SalesForm, ExpenseForm, Settings, Layouts)
│   ├── wwwroot/                       # Static assets (images, css, admin plugins)
│   ├── Program.cs                     # App entry point, dependency injections, configuration
│   └── AGENTS.md                      # AI agent roster
├── docs/                              # Project documentation
├── RT_Solution.slnx                   # Visual Studio solution file
└── appsettings.json                   # Application configurations (Connection strings, logs)
```

---

## 🏁 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Microsoft SQL Server (LocalDB or Express/Enterprise instance)

### 1. Database Configuration
Open `appsettings.json` and verify the `ConnectionStrings.DefaultConnection` matches your local database server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=RetailManagementDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

### 2. Apply Database Migrations
Open your terminal in the project root directory and apply EF Core migrations:
```bash
dotnet ef database update --project DataBaseLayer --startup-project RT_Solution
```

### 3. Run the Application
Start the ASP.NET Core web server:
```bash
dotnet run --project RT_Solution
```
Open [http://localhost:5000](http://localhost:5000) or the port output in your browser to log in.
