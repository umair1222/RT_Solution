using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBaseLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddSortOrderToBackgroundJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Vouchers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Vouchers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "VoucherLines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "VoucherLines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "UnitOfMeasures",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "UnitOfMeasures",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "UnitOfMeasureConversions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "UnitOfMeasureConversions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "SystemSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "SystemSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Suppliers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Suppliers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "StockTransfers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockTransferDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "StockTransferDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockMovements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "StockMovements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockAdjustments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "StockAdjustments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockAdjustmentDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "StockAdjustmentDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Sales",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Sales",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "SaleDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "SaleDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "RoleMenus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "RoleMenus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Returns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Returns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ReturnDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ReturnDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ReportCatalog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ReportCatalog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Quotations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Quotations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "QuotationDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "QuotationDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PurchaseOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "PurchaseOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PurchaseInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "PurchaseInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PurchaseInvoiceDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "PurchaseInvoiceDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Promotions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Promotions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductVariants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ProductVariants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionEntries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ProductionEntries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductBatches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ProductBatches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "POSTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "POSTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "POSTransactionDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "POSTransactionDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Payroll",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Payroll",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Menus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Menus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "LoyaltyType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "LoyaltyType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "LoyaltyProgram",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "LoyaltyProgram",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "LoyaltyPoints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "LoyaltyPoints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Inventory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Inventory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "GrnDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "GrnDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "GoodsReceiptNotes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "GoodsReceiptNotes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "GeneralLedger",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "GeneralLedger",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "EmployeeShifts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "EmployeeShifts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CycleCounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "CycleCounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CycleCountDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "CycleCountDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CustomerAddresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "CustomerAddresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ChartOfAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "ChartOfAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BillOfMaterials",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BillOfMaterials",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BatchTransferLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BatchTransferLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BatchQualityControl",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BatchQualityControl",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BatchInventory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BatchInventory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BatchExpiryAlerts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BatchExpiryAlerts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BatchAllocations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BatchAllocations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BackgroundJobs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "BackgroundJobs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "BackgroundJobs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "AuditLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "AuditLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Attendance",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "Attendance",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "AccountSetup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "AccountSetup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "AccountLedgers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopId",
                table: "AccountLedgers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    CompanyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getutcdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                });

            migrationBuilder.CreateTable(
                name: "Shops",
                columns: table => new
                {
                    ShopId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ShopCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getutcdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shops", x => x.ShopId);
                    table.ForeignKey(
                        name: "FK_Shops_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BackgroundJobLogs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    JobName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getutcdate())"),
                    DurationMs = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    ShopId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BackgroundJobLogs", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_BackgroundJobLogs_BackgroundJobs_JobId",
                        column: x => x.JobId,
                        principalTable: "BackgroundJobs",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BackgroundJobLogs_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId");
                    table.ForeignKey(
                        name: "FK_BackgroundJobLogs_Shops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shops",
                        principalColumn: "ShopId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_CompanyId",
                table: "Vouchers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_ShopId",
                table: "Vouchers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherLines_CompanyId",
                table: "VoucherLines",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherLines_ShopId",
                table: "VoucherLines",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CompanyId",
                table: "Users",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_ShopId",
                table: "Users",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasures_CompanyId",
                table: "UnitOfMeasures",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasures_ShopId",
                table: "UnitOfMeasures",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasureConversions_CompanyId",
                table: "UnitOfMeasureConversions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasureConversions_ShopId",
                table: "UnitOfMeasureConversions",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_CompanyId",
                table: "SystemSettings",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_ShopId",
                table: "SystemSettings",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CompanyId",
                table: "Suppliers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_ShopId",
                table: "Suppliers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfers_CompanyId",
                table: "StockTransfers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfers_ShopId",
                table: "StockTransfers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferDetails_CompanyId",
                table: "StockTransferDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferDetails_ShopId",
                table: "StockTransferDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_CompanyId",
                table: "StockMovements",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_ShopId",
                table: "StockMovements",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_CompanyId",
                table: "StockAdjustments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ShopId",
                table: "StockAdjustments",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustmentDetails_CompanyId",
                table: "StockAdjustmentDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustmentDetails_ShopId",
                table: "StockAdjustmentDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CompanyId",
                table: "Sales",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_ShopId",
                table: "Sales",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetails_CompanyId",
                table: "SaleDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetails_ShopId",
                table: "SaleDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_CompanyId",
                table: "Roles",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_ShopId",
                table: "Roles",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenus_CompanyId",
                table: "RoleMenus",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenus_ShopId",
                table: "RoleMenus",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Returns_CompanyId",
                table: "Returns",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Returns_ShopId",
                table: "Returns",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnDetails_CompanyId",
                table: "ReturnDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnDetails_ShopId",
                table: "ReturnDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCatalog_CompanyId",
                table: "ReportCatalog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCatalog_ShopId",
                table: "ReportCatalog",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_CompanyId",
                table: "Quotations",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_ShopId",
                table: "Quotations",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationDetails_CompanyId",
                table: "QuotationDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationDetails_ShopId",
                table: "QuotationDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId",
                table: "PurchaseOrders",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_ShopId",
                table: "PurchaseOrders",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_CompanyId",
                table: "PurchaseOrderDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_ShopId",
                table: "PurchaseOrderDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoices_CompanyId",
                table: "PurchaseInvoices",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoices_ShopId",
                table: "PurchaseInvoices",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceDetails_CompanyId",
                table: "PurchaseInvoiceDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceDetails_ShopId",
                table: "PurchaseInvoiceDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_CompanyId",
                table: "Promotions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_ShopId",
                table: "Promotions",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_CompanyId",
                table: "ProductVariants",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_ShopId",
                table: "ProductVariants",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CompanyId",
                table: "Products",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ShopId",
                table: "Products",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionEntries_CompanyId",
                table: "ProductionEntries",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionEntries_ShopId",
                table: "ProductionEntries",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_CompanyId",
                table: "ProductBatches",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_ShopId",
                table: "ProductBatches",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_POSTransactions_CompanyId",
                table: "POSTransactions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_POSTransactions_ShopId",
                table: "POSTransactions",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_POSTransactionDetails_CompanyId",
                table: "POSTransactionDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_POSTransactionDetails_ShopId",
                table: "POSTransactionDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_CompanyId",
                table: "Payroll",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_ShopId",
                table: "Payroll",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId",
                table: "Payments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ShopId",
                table: "Payments",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_CompanyId",
                table: "Menus",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_ShopId",
                table: "Menus",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyType_CompanyId",
                table: "LoyaltyType",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyType_ShopId",
                table: "LoyaltyType",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyProgram_CompanyId",
                table: "LoyaltyProgram",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyProgram_ShopId",
                table: "LoyaltyProgram",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyPoints_CompanyId",
                table: "LoyaltyPoints",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyPoints_ShopId",
                table: "LoyaltyPoints",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CompanyId",
                table: "Locations",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ShopId",
                table: "Locations",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_CompanyId",
                table: "Invoices",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ShopId",
                table: "Invoices",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_CompanyId",
                table: "Inventory",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_ShopId",
                table: "Inventory",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_GrnDetails_CompanyId",
                table: "GrnDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_GrnDetails_ShopId",
                table: "GrnDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptNotes_CompanyId",
                table: "GoodsReceiptNotes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptNotes_ShopId",
                table: "GoodsReceiptNotes",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedger_CompanyId",
                table: "GeneralLedger",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedger_ShopId",
                table: "GeneralLedger",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeShifts_CompanyId",
                table: "EmployeeShifts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeShifts_ShopId",
                table: "EmployeeShifts",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_CompanyId",
                table: "Employees",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ShopId",
                table: "Employees",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_CycleCounts_CompanyId",
                table: "CycleCounts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CycleCounts_ShopId",
                table: "CycleCounts",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_CycleCountDetails_CompanyId",
                table: "CycleCountDetails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CycleCountDetails_ShopId",
                table: "CycleCountDetails",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CompanyId",
                table: "Customers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_ShopId",
                table: "Customers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAddresses_CompanyId",
                table: "CustomerAddresses",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAddresses_ShopId",
                table: "CustomerAddresses",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ChartOfAccounts_CompanyId",
                table: "ChartOfAccounts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ChartOfAccounts_ShopId",
                table: "ChartOfAccounts",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CompanyId",
                table: "Categories",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ShopId",
                table: "Categories",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_CompanyId",
                table: "BillOfMaterials",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_ShopId",
                table: "BillOfMaterials",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchTransferLogs_CompanyId",
                table: "BatchTransferLogs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchTransferLogs_ShopId",
                table: "BatchTransferLogs",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchQualityControl_CompanyId",
                table: "BatchQualityControl",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchQualityControl_ShopId",
                table: "BatchQualityControl",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchInventory_CompanyId",
                table: "BatchInventory",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchInventory_ShopId",
                table: "BatchInventory",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchExpiryAlerts_CompanyId",
                table: "BatchExpiryAlerts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchExpiryAlerts_ShopId",
                table: "BatchExpiryAlerts",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchAllocations_CompanyId",
                table: "BatchAllocations",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchAllocations_ShopId",
                table: "BatchAllocations",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundJobs_CompanyId",
                table: "BackgroundJobs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundJobs_ShopId",
                table: "BackgroundJobs",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CompanyId",
                table: "AuditLogs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ShopId",
                table: "AuditLogs",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_CompanyId",
                table: "Attendance",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_ShopId",
                table: "Attendance",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountSetup_CompanyId",
                table: "AccountSetup",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountSetup_ShopId",
                table: "AccountSetup",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountLedgers_CompanyId",
                table: "AccountLedgers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountLedgers_ShopId",
                table: "AccountLedgers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundJobLogs_CompanyId",
                table: "BackgroundJobLogs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundJobLogs_JobId",
                table: "BackgroundJobLogs",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundJobLogs_ShopId",
                table: "BackgroundJobLogs",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Shops_CompanyId",
                table: "Shops",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountLedgers_Companies_CompanyId",
                table: "AccountLedgers",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountLedgers_Shops_ShopId",
                table: "AccountLedgers",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountSetup_Companies_CompanyId",
                table: "AccountSetup",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountSetup_Shops_ShopId",
                table: "AccountSetup",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_Companies_CompanyId",
                table: "Attendance",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_Shops_ShopId",
                table: "Attendance",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Companies_CompanyId",
                table: "AuditLogs",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Shops_ShopId",
                table: "AuditLogs",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BackgroundJobs_Companies_CompanyId",
                table: "BackgroundJobs",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BackgroundJobs_Shops_ShopId",
                table: "BackgroundJobs",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchAllocations_Companies_CompanyId",
                table: "BatchAllocations",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchAllocations_Shops_ShopId",
                table: "BatchAllocations",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchExpiryAlerts_Companies_CompanyId",
                table: "BatchExpiryAlerts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchExpiryAlerts_Shops_ShopId",
                table: "BatchExpiryAlerts",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchInventory_Companies_CompanyId",
                table: "BatchInventory",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchInventory_Shops_ShopId",
                table: "BatchInventory",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchQualityControl_Companies_CompanyId",
                table: "BatchQualityControl",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchQualityControl_Shops_ShopId",
                table: "BatchQualityControl",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchTransferLogs_Companies_CompanyId",
                table: "BatchTransferLogs",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchTransferLogs_Shops_ShopId",
                table: "BatchTransferLogs",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_BillOfMaterials_Companies_CompanyId",
                table: "BillOfMaterials",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_BillOfMaterials_Shops_ShopId",
                table: "BillOfMaterials",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Companies_CompanyId",
                table: "Categories",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Shops_ShopId",
                table: "Categories",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChartOfAccounts_Companies_CompanyId",
                table: "ChartOfAccounts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChartOfAccounts_Shops_ShopId",
                table: "ChartOfAccounts",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAddresses_Companies_CompanyId",
                table: "CustomerAddresses",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAddresses_Shops_ShopId",
                table: "CustomerAddresses",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Companies_CompanyId",
                table: "Customers",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Shops_ShopId",
                table: "Customers",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_CycleCountDetails_Companies_CompanyId",
                table: "CycleCountDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CycleCountDetails_Shops_ShopId",
                table: "CycleCountDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_CycleCounts_Companies_CompanyId",
                table: "CycleCounts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CycleCounts_Shops_ShopId",
                table: "CycleCounts",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Companies_CompanyId",
                table: "Employees",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Shops_ShopId",
                table: "Employees",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeShifts_Companies_CompanyId",
                table: "EmployeeShifts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeShifts_Shops_ShopId",
                table: "EmployeeShifts",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneralLedger_Companies_CompanyId",
                table: "GeneralLedger",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneralLedger_Shops_ShopId",
                table: "GeneralLedger",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceiptNotes_Companies_CompanyId",
                table: "GoodsReceiptNotes",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceiptNotes_Shops_ShopId",
                table: "GoodsReceiptNotes",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_GrnDetails_Companies_CompanyId",
                table: "GrnDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GrnDetails_Shops_ShopId",
                table: "GrnDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Companies_CompanyId",
                table: "Inventory",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Shops_ShopId",
                table: "Inventory",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Companies_CompanyId",
                table: "Invoices",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Shops_ShopId",
                table: "Invoices",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Companies_CompanyId",
                table: "Locations",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Shops_ShopId",
                table: "Locations",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyPoints_Companies_CompanyId",
                table: "LoyaltyPoints",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyPoints_Shops_ShopId",
                table: "LoyaltyPoints",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyProgram_Companies_CompanyId",
                table: "LoyaltyProgram",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyProgram_Shops_ShopId",
                table: "LoyaltyProgram",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyType_Companies_CompanyId",
                table: "LoyaltyType",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyType_Shops_ShopId",
                table: "LoyaltyType",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_Companies_CompanyId",
                table: "Menus",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_Shops_ShopId",
                table: "Menus",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Companies_CompanyId",
                table: "Payments",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Shops_ShopId",
                table: "Payments",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payroll_Companies_CompanyId",
                table: "Payroll",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payroll_Shops_ShopId",
                table: "Payroll",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_POSTransactionDetails_Companies_CompanyId",
                table: "POSTransactionDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_POSTransactionDetails_Shops_ShopId",
                table: "POSTransactionDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_POSTransactions_Companies_CompanyId",
                table: "POSTransactions",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_POSTransactions_Shops_ShopId",
                table: "POSTransactions",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBatches_Companies_CompanyId",
                table: "ProductBatches",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBatches_Shops_ShopId",
                table: "ProductBatches",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionEntries_Companies_CompanyId",
                table: "ProductionEntries",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionEntries_Shops_ShopId",
                table: "ProductionEntries",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Companies_CompanyId",
                table: "Products",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Shops_ShopId",
                table: "Products",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductVariants_Companies_CompanyId",
                table: "ProductVariants",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductVariants_Shops_ShopId",
                table: "ProductVariants",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Companies_CompanyId",
                table: "Promotions",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceDetails_Companies_CompanyId",
                table: "PurchaseInvoiceDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceDetails_Shops_ShopId",
                table: "PurchaseInvoiceDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoices_Companies_CompanyId",
                table: "PurchaseInvoices",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoices_Shops_ShopId",
                table: "PurchaseInvoices",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_Companies_CompanyId",
                table: "PurchaseOrderDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_Shops_ShopId",
                table: "PurchaseOrderDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Companies_CompanyId",
                table: "PurchaseOrders",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Shops_ShopId",
                table: "PurchaseOrders",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationDetails_Companies_CompanyId",
                table: "QuotationDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationDetails_Shops_ShopId",
                table: "QuotationDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quotations_Companies_CompanyId",
                table: "Quotations",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quotations_Shops_ShopId",
                table: "Quotations",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportCatalog_Companies_CompanyId",
                table: "ReportCatalog",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportCatalog_Shops_ShopId",
                table: "ReportCatalog",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnDetails_Companies_CompanyId",
                table: "ReturnDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnDetails_Shops_ShopId",
                table: "ReturnDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Returns_Companies_CompanyId",
                table: "Returns",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Returns_Shops_ShopId",
                table: "Returns",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoleMenus_Companies_CompanyId",
                table: "RoleMenus",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoleMenus_Shops_ShopId",
                table: "RoleMenus",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Companies_CompanyId",
                table: "Roles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Shops_ShopId",
                table: "Roles",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleDetails_Companies_CompanyId",
                table: "SaleDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleDetails_Shops_ShopId",
                table: "SaleDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Companies_CompanyId",
                table: "Sales",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Shops_ShopId",
                table: "Sales",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustmentDetails_Companies_CompanyId",
                table: "StockAdjustmentDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustmentDetails_Shops_ShopId",
                table: "StockAdjustmentDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_Companies_CompanyId",
                table: "StockAdjustments",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_Shops_ShopId",
                table: "StockAdjustments",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Companies_CompanyId",
                table: "StockMovements",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Shops_ShopId",
                table: "StockMovements",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferDetails_Companies_CompanyId",
                table: "StockTransferDetails",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferDetails_Shops_ShopId",
                table: "StockTransferDetails",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransfers_Companies_CompanyId",
                table: "StockTransfers",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransfers_Shops_ShopId",
                table: "StockTransfers",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Companies_CompanyId",
                table: "Suppliers",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Shops_ShopId",
                table: "Suppliers",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSettings_Companies_CompanyId",
                table: "SystemSettings",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSettings_Shops_ShopId",
                table: "SystemSettings",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasureConversions_Companies_CompanyId",
                table: "UnitOfMeasureConversions",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasureConversions_Shops_ShopId",
                table: "UnitOfMeasureConversions",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasures_Companies_CompanyId",
                table: "UnitOfMeasures",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasures_Shops_ShopId",
                table: "UnitOfMeasures",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Companies_CompanyId",
                table: "Users",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherLines_Companies_CompanyId",
                table: "VoucherLines",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherLines_Shops_ShopId",
                table: "VoucherLines",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vouchers_Companies_CompanyId",
                table: "Vouchers",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vouchers_Shops_ShopId",
                table: "Vouchers",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "ShopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountLedgers_Companies_CompanyId",
                table: "AccountLedgers");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountLedgers_Shops_ShopId",
                table: "AccountLedgers");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountSetup_Companies_CompanyId",
                table: "AccountSetup");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountSetup_Shops_ShopId",
                table: "AccountSetup");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_Companies_CompanyId",
                table: "Attendance");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_Shops_ShopId",
                table: "Attendance");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Companies_CompanyId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Shops_ShopId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_BackgroundJobs_Companies_CompanyId",
                table: "BackgroundJobs");

            migrationBuilder.DropForeignKey(
                name: "FK_BackgroundJobs_Shops_ShopId",
                table: "BackgroundJobs");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchAllocations_Companies_CompanyId",
                table: "BatchAllocations");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchAllocations_Shops_ShopId",
                table: "BatchAllocations");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchExpiryAlerts_Companies_CompanyId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchExpiryAlerts_Shops_ShopId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchInventory_Companies_CompanyId",
                table: "BatchInventory");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchInventory_Shops_ShopId",
                table: "BatchInventory");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchQualityControl_Companies_CompanyId",
                table: "BatchQualityControl");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchQualityControl_Shops_ShopId",
                table: "BatchQualityControl");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchTransferLogs_Companies_CompanyId",
                table: "BatchTransferLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchTransferLogs_Shops_ShopId",
                table: "BatchTransferLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_BillOfMaterials_Companies_CompanyId",
                table: "BillOfMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_BillOfMaterials_Shops_ShopId",
                table: "BillOfMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Companies_CompanyId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Shops_ShopId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_ChartOfAccounts_Companies_CompanyId",
                table: "ChartOfAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_ChartOfAccounts_Shops_ShopId",
                table: "ChartOfAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAddresses_Companies_CompanyId",
                table: "CustomerAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAddresses_Shops_ShopId",
                table: "CustomerAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Companies_CompanyId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Shops_ShopId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_CycleCountDetails_Companies_CompanyId",
                table: "CycleCountDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CycleCountDetails_Shops_ShopId",
                table: "CycleCountDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CycleCounts_Companies_CompanyId",
                table: "CycleCounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CycleCounts_Shops_ShopId",
                table: "CycleCounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Companies_CompanyId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Shops_ShopId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeShifts_Companies_CompanyId",
                table: "EmployeeShifts");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeShifts_Shops_ShopId",
                table: "EmployeeShifts");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneralLedger_Companies_CompanyId",
                table: "GeneralLedger");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneralLedger_Shops_ShopId",
                table: "GeneralLedger");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceiptNotes_Companies_CompanyId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceiptNotes_Shops_ShopId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GrnDetails_Companies_CompanyId",
                table: "GrnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_GrnDetails_Shops_ShopId",
                table: "GrnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Companies_CompanyId",
                table: "Inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Shops_ShopId",
                table: "Inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Companies_CompanyId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Shops_ShopId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Companies_CompanyId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Shops_ShopId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyPoints_Companies_CompanyId",
                table: "LoyaltyPoints");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyPoints_Shops_ShopId",
                table: "LoyaltyPoints");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyProgram_Companies_CompanyId",
                table: "LoyaltyProgram");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyProgram_Shops_ShopId",
                table: "LoyaltyProgram");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyType_Companies_CompanyId",
                table: "LoyaltyType");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyType_Shops_ShopId",
                table: "LoyaltyType");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_Companies_CompanyId",
                table: "Menus");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_Shops_ShopId",
                table: "Menus");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Companies_CompanyId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Shops_ShopId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payroll_Companies_CompanyId",
                table: "Payroll");

            migrationBuilder.DropForeignKey(
                name: "FK_Payroll_Shops_ShopId",
                table: "Payroll");

            migrationBuilder.DropForeignKey(
                name: "FK_POSTransactionDetails_Companies_CompanyId",
                table: "POSTransactionDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_POSTransactionDetails_Shops_ShopId",
                table: "POSTransactionDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_POSTransactions_Companies_CompanyId",
                table: "POSTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_POSTransactions_Shops_ShopId",
                table: "POSTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductBatches_Companies_CompanyId",
                table: "ProductBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductBatches_Shops_ShopId",
                table: "ProductBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionEntries_Companies_CompanyId",
                table: "ProductionEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionEntries_Shops_ShopId",
                table: "ProductionEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Companies_CompanyId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Shops_ShopId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductVariants_Companies_CompanyId",
                table: "ProductVariants");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductVariants_Shops_ShopId",
                table: "ProductVariants");

            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Companies_CompanyId",
                table: "Promotions");

            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceDetails_Companies_CompanyId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceDetails_Shops_ShopId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoices_Companies_CompanyId",
                table: "PurchaseInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoices_Shops_ShopId",
                table: "PurchaseInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_Companies_CompanyId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_Shops_ShopId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Companies_CompanyId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Shops_ShopId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationDetails_Companies_CompanyId",
                table: "QuotationDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationDetails_Shops_ShopId",
                table: "QuotationDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Quotations_Companies_CompanyId",
                table: "Quotations");

            migrationBuilder.DropForeignKey(
                name: "FK_Quotations_Shops_ShopId",
                table: "Quotations");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportCatalog_Companies_CompanyId",
                table: "ReportCatalog");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportCatalog_Shops_ShopId",
                table: "ReportCatalog");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnDetails_Companies_CompanyId",
                table: "ReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnDetails_Shops_ShopId",
                table: "ReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Returns_Companies_CompanyId",
                table: "Returns");

            migrationBuilder.DropForeignKey(
                name: "FK_Returns_Shops_ShopId",
                table: "Returns");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleMenus_Companies_CompanyId",
                table: "RoleMenus");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleMenus_Shops_ShopId",
                table: "RoleMenus");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Companies_CompanyId",
                table: "Roles");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Shops_ShopId",
                table: "Roles");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleDetails_Companies_CompanyId",
                table: "SaleDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleDetails_Shops_ShopId",
                table: "SaleDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Companies_CompanyId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Shops_ShopId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustmentDetails_Companies_CompanyId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustmentDetails_Shops_ShopId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_Companies_CompanyId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_Shops_ShopId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Companies_CompanyId",
                table: "StockMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Shops_ShopId",
                table: "StockMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferDetails_Companies_CompanyId",
                table: "StockTransferDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferDetails_Shops_ShopId",
                table: "StockTransferDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransfers_Companies_CompanyId",
                table: "StockTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransfers_Shops_ShopId",
                table: "StockTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Companies_CompanyId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Shops_ShopId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSettings_Companies_CompanyId",
                table: "SystemSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSettings_Shops_ShopId",
                table: "SystemSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasureConversions_Companies_CompanyId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasureConversions_Shops_ShopId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasures_Companies_CompanyId",
                table: "UnitOfMeasures");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasures_Shops_ShopId",
                table: "UnitOfMeasures");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Companies_CompanyId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherLines_Companies_CompanyId",
                table: "VoucherLines");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherLines_Shops_ShopId",
                table: "VoucherLines");

            migrationBuilder.DropForeignKey(
                name: "FK_Vouchers_Companies_CompanyId",
                table: "Vouchers");

            migrationBuilder.DropForeignKey(
                name: "FK_Vouchers_Shops_ShopId",
                table: "Vouchers");

            migrationBuilder.DropTable(
                name: "BackgroundJobLogs");

            migrationBuilder.DropTable(
                name: "Shops");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Vouchers_CompanyId",
                table: "Vouchers");

            migrationBuilder.DropIndex(
                name: "IX_Vouchers_ShopId",
                table: "Vouchers");

            migrationBuilder.DropIndex(
                name: "IX_VoucherLines_CompanyId",
                table: "VoucherLines");

            migrationBuilder.DropIndex(
                name: "IX_VoucherLines_ShopId",
                table: "VoucherLines");

            migrationBuilder.DropIndex(
                name: "IX_Users_CompanyId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ShopId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasures_CompanyId",
                table: "UnitOfMeasures");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasures_ShopId",
                table: "UnitOfMeasures");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasureConversions_CompanyId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasureConversions_ShopId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSettings_CompanyId",
                table: "SystemSettings");

            migrationBuilder.DropIndex(
                name: "IX_SystemSettings_ShopId",
                table: "SystemSettings");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_CompanyId",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_ShopId",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_StockTransfers_CompanyId",
                table: "StockTransfers");

            migrationBuilder.DropIndex(
                name: "IX_StockTransfers_ShopId",
                table: "StockTransfers");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferDetails_CompanyId",
                table: "StockTransferDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferDetails_ShopId",
                table: "StockTransferDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockMovements_CompanyId",
                table: "StockMovements");

            migrationBuilder.DropIndex(
                name: "IX_StockMovements_ShopId",
                table: "StockMovements");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_CompanyId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_ShopId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustmentDetails_CompanyId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustmentDetails_ShopId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropIndex(
                name: "IX_Sales_CompanyId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_ShopId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_SaleDetails_CompanyId",
                table: "SaleDetails");

            migrationBuilder.DropIndex(
                name: "IX_SaleDetails_ShopId",
                table: "SaleDetails");

            migrationBuilder.DropIndex(
                name: "IX_Roles_CompanyId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_ShopId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_RoleMenus_CompanyId",
                table: "RoleMenus");

            migrationBuilder.DropIndex(
                name: "IX_RoleMenus_ShopId",
                table: "RoleMenus");

            migrationBuilder.DropIndex(
                name: "IX_Returns_CompanyId",
                table: "Returns");

            migrationBuilder.DropIndex(
                name: "IX_Returns_ShopId",
                table: "Returns");

            migrationBuilder.DropIndex(
                name: "IX_ReturnDetails_CompanyId",
                table: "ReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_ReturnDetails_ShopId",
                table: "ReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_ReportCatalog_CompanyId",
                table: "ReportCatalog");

            migrationBuilder.DropIndex(
                name: "IX_ReportCatalog_ShopId",
                table: "ReportCatalog");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_CompanyId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_ShopId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_QuotationDetails_CompanyId",
                table: "QuotationDetails");

            migrationBuilder.DropIndex(
                name: "IX_QuotationDetails_ShopId",
                table: "QuotationDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_CompanyId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_ShopId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_CompanyId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_ShopId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoices_CompanyId",
                table: "PurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoices_ShopId",
                table: "PurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoiceDetails_CompanyId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoiceDetails_ShopId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_CompanyId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_ShopId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariants_CompanyId",
                table: "ProductVariants");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariants_ShopId",
                table: "ProductVariants");

            migrationBuilder.DropIndex(
                name: "IX_Products_CompanyId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_ShopId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ProductionEntries_CompanyId",
                table: "ProductionEntries");

            migrationBuilder.DropIndex(
                name: "IX_ProductionEntries_ShopId",
                table: "ProductionEntries");

            migrationBuilder.DropIndex(
                name: "IX_ProductBatches_CompanyId",
                table: "ProductBatches");

            migrationBuilder.DropIndex(
                name: "IX_ProductBatches_ShopId",
                table: "ProductBatches");

            migrationBuilder.DropIndex(
                name: "IX_POSTransactions_CompanyId",
                table: "POSTransactions");

            migrationBuilder.DropIndex(
                name: "IX_POSTransactions_ShopId",
                table: "POSTransactions");

            migrationBuilder.DropIndex(
                name: "IX_POSTransactionDetails_CompanyId",
                table: "POSTransactionDetails");

            migrationBuilder.DropIndex(
                name: "IX_POSTransactionDetails_ShopId",
                table: "POSTransactionDetails");

            migrationBuilder.DropIndex(
                name: "IX_Payroll_CompanyId",
                table: "Payroll");

            migrationBuilder.DropIndex(
                name: "IX_Payroll_ShopId",
                table: "Payroll");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CompanyId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_ShopId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Menus_CompanyId",
                table: "Menus");

            migrationBuilder.DropIndex(
                name: "IX_Menus_ShopId",
                table: "Menus");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyType_CompanyId",
                table: "LoyaltyType");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyType_ShopId",
                table: "LoyaltyType");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyProgram_CompanyId",
                table: "LoyaltyProgram");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyProgram_ShopId",
                table: "LoyaltyProgram");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyPoints_CompanyId",
                table: "LoyaltyPoints");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyPoints_ShopId",
                table: "LoyaltyPoints");

            migrationBuilder.DropIndex(
                name: "IX_Locations_CompanyId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_ShopId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_CompanyId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_ShopId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_CompanyId",
                table: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_ShopId",
                table: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_GrnDetails_CompanyId",
                table: "GrnDetails");

            migrationBuilder.DropIndex(
                name: "IX_GrnDetails_ShopId",
                table: "GrnDetails");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceiptNotes_CompanyId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceiptNotes_ShopId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropIndex(
                name: "IX_GeneralLedger_CompanyId",
                table: "GeneralLedger");

            migrationBuilder.DropIndex(
                name: "IX_GeneralLedger_ShopId",
                table: "GeneralLedger");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeShifts_CompanyId",
                table: "EmployeeShifts");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeShifts_ShopId",
                table: "EmployeeShifts");

            migrationBuilder.DropIndex(
                name: "IX_Employees_CompanyId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ShopId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_CycleCounts_CompanyId",
                table: "CycleCounts");

            migrationBuilder.DropIndex(
                name: "IX_CycleCounts_ShopId",
                table: "CycleCounts");

            migrationBuilder.DropIndex(
                name: "IX_CycleCountDetails_CompanyId",
                table: "CycleCountDetails");

            migrationBuilder.DropIndex(
                name: "IX_CycleCountDetails_ShopId",
                table: "CycleCountDetails");

            migrationBuilder.DropIndex(
                name: "IX_Customers_CompanyId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_ShopId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_CustomerAddresses_CompanyId",
                table: "CustomerAddresses");

            migrationBuilder.DropIndex(
                name: "IX_CustomerAddresses_ShopId",
                table: "CustomerAddresses");

            migrationBuilder.DropIndex(
                name: "IX_ChartOfAccounts_CompanyId",
                table: "ChartOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_ChartOfAccounts_ShopId",
                table: "ChartOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CompanyId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_ShopId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_BillOfMaterials_CompanyId",
                table: "BillOfMaterials");

            migrationBuilder.DropIndex(
                name: "IX_BillOfMaterials_ShopId",
                table: "BillOfMaterials");

            migrationBuilder.DropIndex(
                name: "IX_BatchTransferLogs_CompanyId",
                table: "BatchTransferLogs");

            migrationBuilder.DropIndex(
                name: "IX_BatchTransferLogs_ShopId",
                table: "BatchTransferLogs");

            migrationBuilder.DropIndex(
                name: "IX_BatchQualityControl_CompanyId",
                table: "BatchQualityControl");

            migrationBuilder.DropIndex(
                name: "IX_BatchQualityControl_ShopId",
                table: "BatchQualityControl");

            migrationBuilder.DropIndex(
                name: "IX_BatchInventory_CompanyId",
                table: "BatchInventory");

            migrationBuilder.DropIndex(
                name: "IX_BatchInventory_ShopId",
                table: "BatchInventory");

            migrationBuilder.DropIndex(
                name: "IX_BatchExpiryAlerts_CompanyId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropIndex(
                name: "IX_BatchExpiryAlerts_ShopId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropIndex(
                name: "IX_BatchAllocations_CompanyId",
                table: "BatchAllocations");

            migrationBuilder.DropIndex(
                name: "IX_BatchAllocations_ShopId",
                table: "BatchAllocations");

            migrationBuilder.DropIndex(
                name: "IX_BackgroundJobs_CompanyId",
                table: "BackgroundJobs");

            migrationBuilder.DropIndex(
                name: "IX_BackgroundJobs_ShopId",
                table: "BackgroundJobs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_CompanyId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_ShopId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_Attendance_CompanyId",
                table: "Attendance");

            migrationBuilder.DropIndex(
                name: "IX_Attendance_ShopId",
                table: "Attendance");

            migrationBuilder.DropIndex(
                name: "IX_AccountSetup_CompanyId",
                table: "AccountSetup");

            migrationBuilder.DropIndex(
                name: "IX_AccountSetup_ShopId",
                table: "AccountSetup");

            migrationBuilder.DropIndex(
                name: "IX_AccountLedgers_CompanyId",
                table: "AccountLedgers");

            migrationBuilder.DropIndex(
                name: "IX_AccountLedgers_ShopId",
                table: "AccountLedgers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Vouchers");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Vouchers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "VoucherLines");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "VoucherLines");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "UnitOfMeasures");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "UnitOfMeasures");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "UnitOfMeasureConversions");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockTransfers");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "StockTransfers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockTransferDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "StockTransferDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "StockAdjustmentDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "SaleDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "SaleDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "RoleMenus");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "RoleMenus");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Returns");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Returns");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ReturnDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ReturnDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ReportCatalog");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ReportCatalog");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "QuotationDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "QuotationDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "PurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "PurchaseInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionEntries");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ProductionEntries");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductBatches");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ProductBatches");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "POSTransactions");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "POSTransactions");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "POSTransactionDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "POSTransactionDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Payroll");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Payroll");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "LoyaltyType");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "LoyaltyType");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "LoyaltyProgram");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "LoyaltyProgram");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "LoyaltyPoints");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "LoyaltyPoints");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "GrnDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "GrnDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "GoodsReceiptNotes");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "GeneralLedger");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "GeneralLedger");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "EmployeeShifts");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "EmployeeShifts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CycleCounts");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "CycleCounts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CycleCountDetails");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "CycleCountDetails");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CustomerAddresses");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "CustomerAddresses");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ChartOfAccounts");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "ChartOfAccounts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BatchTransferLogs");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BatchTransferLogs");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BatchQualityControl");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BatchQualityControl");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BatchInventory");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BatchInventory");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BatchExpiryAlerts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BatchAllocations");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BatchAllocations");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BackgroundJobs");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "BackgroundJobs");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "BackgroundJobs");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AccountSetup");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "AccountSetup");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AccountLedgers");

            migrationBuilder.DropColumn(
                name: "ShopId",
                table: "AccountLedgers");
        }
    }
}
