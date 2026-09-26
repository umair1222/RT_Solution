using System;
using System.Threading.Tasks;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        #region Specific Repositories
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISaleRepository Sales { get; }
        ISaleDetailRepository SaleDetails { get; }
        IBatchRepository Batches { get; }
        IInventoryRepository Inventories { get; }
        IPurchaseOrderRepository PurchaseOrders { get; }
        ILocationRepository Locations { get; }
        ICategoryRepository Categories { get; }
        ISupplierRepository Suppliers { get; }
        IEmployeeRepository Employees { get; }
        IPaymentRepository Payments { get; }
        IStockMovementRepository StockMovements { get; }
        IQuotationRepository Quotations { get; }
        IUserRepository Users { get; }
        IPromotionRepository Promotions { get; }
        IGoodsReceiptNoteRepository GoodsReceiptNotes { get; }
        ISystemSettingRepository SystemSettings { get; }
        IUnitOfMeasureConversionRepository UnitOfMeasureConversions { get; }
        IMenuService MenuService { get; }
        IReturnRepository Returns { get; }
        IRepository<ReturnDetail> ReturnDetails { get; }
        IRepository<BackgroundJob> BackgroundJobs { get; }
        IRepository<BackgroundJobLog> BackgroundJobLogs { get; }
        IRepository<Company> Companies { get; }
        IRepository<Shop> Shops { get; }
        IRepository<CustomerGroup> CustomerGroups { get; }
        IRepository<EmployeeFingerprint> EmployeeFingerprints { get; }

        #endregion

        #region Generic Repositories (for less used entities)
        IRepository<CustomerAddress> CustomerAddresses { get; }
        IRepository<EmployeeShift> EmployeeShifts { get; }
        IRepository<Attendance> Attendances { get; }
        IRepository<LoyaltyPoint> LoyaltyPoints { get; }
        IRepository<LoyaltyProgram> LoyaltyPrograms { get; }
        IRepository<LoyaltyType> LoyaltyTypes { get; }
        IRepository<Payroll> Payrolls { get; }
        IRepository<ProductBatch> ProductBatches { get; }
        IRepository<ProductVariant> ProductVariants { get; }
        IRepository<QuotationDetail> QuotationDetails { get; }
        IRepository<PurchaseOrderDetail> PurchaseOrderDetails { get; }
        IRepository<BatchInventory> BatchInventories { get; }
        IRepository<BatchAllocation> BatchAllocations { get; }
        IRepository<BatchExpiryAlert> BatchExpiryAlerts { get; }
        IRepository<BatchQualityControl> BatchQualityControls { get; }
        IRepository<BatchTransferLog> BatchTransferLogs { get; }
        IRepository<CycleCount> CycleCounts { get; }
        IRepository<CycleCountDetail> CycleCountDetails { get; }
        IRepository<GeneralLedger> GeneralLedgers { get; }
        IRepository<GrnDetail> GrnDetails { get; }
        IRepository<ChartOfAccount> ChartOfAccounts { get; }
        IRepository<StockTransfer> StockTransfers { get; }
        IRepository<StockTransferDetail> StockTransferDetails { get; }
        IRepository<AuditLog> AuditLogs { get; }
        IRepository<StockAdjustment> StockAdjustments { get; }
        IRepository<StockAdjustmentDetail> StockAdjustmentDetails { get; }
        IRepository<Role> Roles { get; }
        IRepository<Menu> Menus { get; }
        IRepository<RoleMenu> RoleMenus { get; }
        IRepository<UnitOfMeasure> UnitOfMeasures { get; }
        IRepository<PurchaseInvoice> PurchaseInvoices { get; }
        IRepository<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; }
        IRepository<AccountLedger> AccountLedgers { get; }
        IRepository<Voucher> Vouchers { get; }
        IRepository<VoucherLine> VoucherLines { get; }
        IRepository<BillOfMaterial> BillOfMaterials { get; }
        IRepository<ProductionEntry> ProductionEntries { get; }
        IRepository<ReportCatalog> ReportCatalogs { get; }
        IRepository<AccountSetup> AccountSetups { get; }
        IRepository<PricingTemplate> PricingTemplates { get; }
        IRepository<CashierShift> CashierShifts { get; }

        #endregion

        #region Save Changes
        Task<int> SaveChangesAsync();
        #endregion

        #region Transactions
        Task<bool> BeginTransactionAsync();
        Task<bool> CommitTransactionAsync();
        Task<bool> RollbackTransactionAsync();
        Task ExecuteStrategyAsync(Func<Task> action);
        Task<T> ExecuteStrategyAsync<T>(Func<Task<T>> action);
        #endregion
    }
}
