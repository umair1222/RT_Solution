using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;
using ImplementationLayer.Repositories;
using DataBaseLayer.Services;

namespace ImplementationLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RetailDbContext _context;
        private IDbContextTransaction _transaction;

        #region Specific Repository Fields
        private ISaleRepository _saleRepository;
        private ISaleDetailRepository _saleDetailRepository;
        private IProductRepository _productRepository;
        private ICustomerRepository _customerRepository;
        private IBatchRepository _batchRepository;
        private IInventoryRepository _inventoryRepository;
        private IPurchaseOrderRepository _purchaseOrderRepository;
        private ILocationRepository _locationRepository;
        private ICategoryRepository _categoryRepository;
        private ISupplierRepository _supplierRepository;
        private IEmployeeRepository _employeeRepository;
        private IPaymentRepository _paymentRepository;
        private IStockMovementRepository _stockMovementRepository;
        private IQuotationRepository _quotationRepository;
        private IUserRepository _userRepository;
        private IPromotionRepository _promotionRepository;
        private IGoodsReceiptNoteRepository _goodsReceiptNoteRepository;
        private ISystemSettingRepository _systemSettingRepositorySpecific;
        private IUnitOfMeasureConversionRepository _unitOfMeasureConversionRepository;
        private IMenuService _MenuService;
        private IReturnRepository _returnRepository;
        private IRepository<ReturnDetail> _returnDetailRepository;


        #endregion

        #region Generic Repository Fields
        private IRepository<CustomerAddress> _customerAddressRepository;
        private IRepository<EmployeeShift> _employeeShiftRepository;
        private IRepository<Attendance> _attendanceRepository;
        private IRepository<LoyaltyPoint> _loyaltyPointRepository;
        private IRepository<LoyaltyProgram> _loyaltyProgramRepository;
        private IRepository<LoyaltyType> _loyaltyTypes;
        private IRepository<Payroll> _payrollRepository;
        private IRepository<ProductBatch> _productBatchRepository;
        private IRepository<PurchaseInvoice> _purchaseInvoiceRepository;
        private IRepository<PurchaseInvoiceDetail> _purchaseInvoiceDetailRepository;
        private IRepository<AccountLedger> _accountLedgerRepository;
        private IRepository<QuotationDetail> _quotationDetailRepository;
        private IRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository;
        private IRepository<BatchInventory> _batchInventoryRepository;
        private IRepository<BatchAllocation> _batchAllocationRepository;
        private IRepository<BatchExpiryAlert> _batchExpiryAlertRepository;
        private IRepository<BatchQualityControl> _batchQualityControlRepository;
        private IRepository<BatchTransferLog> _batchTransferLogRepository;
        private IRepository<CycleCount> _cycleCountRepository;
        private IRepository<CycleCountDetail> _cycleCountDetailRepository;
        private IRepository<GeneralLedger> _generalLedgerRepository;
        private IRepository<GrnDetail> _grnDetailRepository;
        private IRepository<ChartOfAccount> _chartOfAccountRepository;
        private IRepository<StockTransfer> _stockTransferRepository;
        private IRepository<StockTransferDetail> _stockTransferDetailRepository;
        private IRepository<AuditLog> _auditLogRepository;
        private IRepository<Product> _Product;
        private IRepository<Role> _roleRepository;
        private IRepository<Menu> _menuRepository;
        private IRepository<RoleMenu> _roleMenuRepository;
        private IRepository<ProductVariant> _productVariantRepository;
        private IRepository<UnitOfMeasure> _unitOfMeasureRepository;
        private IRepository<StockAdjustment> _stockAdjustmentRepository;
        private IRepository<StockAdjustmentDetail> _stockAdjustmentDetailRepository;
        private IRepository<Voucher> _voucherRepository;
        private IRepository<VoucherLine> _voucherLineRepository;
        private IRepository<BillOfMaterial> _billOfMaterialsRepository;
        private IRepository<ProductionEntry> _productionEntryRepository;
        private IRepository<ReportCatalog> _reportCatalogRepository;
        private IRepository<AccountSetup> _accountSetupRepository;
        private IRepository<PricingTemplate> _pricingTemplateRepository;
        private IRepository<CashierShift> _cashierShiftRepository;

        

        #endregion

        public UnitOfWork(RetailDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region Specific Repository Properties
        public ISaleRepository Sales => _saleRepository ??= new SaleRepository(_context);
        public ISaleDetailRepository SaleDetails => _saleDetailRepository ??= new SaleDetailRepository(_context);
        public IProductRepository Products => _productRepository ??= new ProductRepository(_context);
        public ICustomerRepository Customers => _customerRepository ??= new CustomerRepository(_context);
        public IBatchRepository Batches => _batchRepository ??= new BatchRepository(_context);
        public IInventoryRepository Inventories => _inventoryRepository ??= new InventoryRepository(_context);
        public IPurchaseOrderRepository PurchaseOrders => _purchaseOrderRepository ??= new PurchaseOrderRepository(_context);
        public ILocationRepository Locations => _locationRepository ??= new LocationRepository(_context);
        public ICategoryRepository Categories => _categoryRepository ??= new CategoryRepository(_context);
        public ISupplierRepository Suppliers => _supplierRepository ??= new SupplierRepository(_context);
        public IEmployeeRepository Employees => _employeeRepository ??= new EmployeeRepository(_context);
        public IPaymentRepository Payments => _paymentRepository ??= new PaymentRepository(_context);
        public IStockMovementRepository StockMovements => _stockMovementRepository ??= new StockMovementRepository(_context);
        public IQuotationRepository Quotations => _quotationRepository ??= new QuotationRepository(_context);
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IPromotionRepository Promotions => _promotionRepository ??= new PromotionRepository(_context);
        public IGoodsReceiptNoteRepository GoodsReceiptNotes => _goodsReceiptNoteRepository ??= new GoodsReceiptNoteRepository(_context);
        public ISystemSettingRepository SystemSettings => _systemSettingRepositorySpecific ??= new SystemSettingRepository(_context);
        public IUnitOfMeasureConversionRepository UnitOfMeasureConversions => _unitOfMeasureConversionRepository ??= new UnitOfMeasureConversionRepository(_context);
        public IMenuService MenuService => _MenuService ??= new MenuService(_context);
        public IReturnRepository Returns => _returnRepository ??= new ReturnRepository(_context);
        private IRepository<BackgroundJob> _backgroundJobRepository;
        private IRepository<BackgroundJobLog> _backgroundJobLogRepository;
        private IRepository<Company> _companyRepository;
        private IRepository<Shop> _shopRepository;
        private IRepository<CustomerGroup> _customerGroupRepository;
        private IRepository<EmployeeFingerprint> _employeeFingerprintRepository;

        public IRepository<ReturnDetail> ReturnDetails => _returnDetailRepository ??= new Repository<ReturnDetail>(_context);
        public IRepository<BackgroundJob> BackgroundJobs => _backgroundJobRepository ??= new Repository<BackgroundJob>(_context);
        public IRepository<BackgroundJobLog> BackgroundJobLogs => _backgroundJobLogRepository ??= new Repository<BackgroundJobLog>(_context);
        public IRepository<Company> Companies => _companyRepository ??= new Repository<Company>(_context);
        public IRepository<Shop> Shops => _shopRepository ??= new Repository<Shop>(_context);
        public IRepository<CustomerGroup> CustomerGroups => _customerGroupRepository ??= new Repository<CustomerGroup>(_context);
        public IRepository<EmployeeFingerprint> EmployeeFingerprints => _employeeFingerprintRepository ??= new Repository<EmployeeFingerprint>(_context);

                

        #endregion

        #region Generic Repository Properties
        public IRepository<CustomerAddress> CustomerAddresses => _customerAddressRepository ??= new Repository<CustomerAddress>(_context);
        public IRepository<EmployeeShift> EmployeeShifts => _employeeShiftRepository ??= new Repository<EmployeeShift>(_context);
        public IRepository<Attendance> Attendances => _attendanceRepository ??= new Repository<Attendance>(_context);
        public IRepository<LoyaltyPoint> LoyaltyPoints => _loyaltyPointRepository ??= new Repository<LoyaltyPoint>(_context);
        public IRepository<LoyaltyProgram> LoyaltyPrograms => _loyaltyProgramRepository ??= new Repository<LoyaltyProgram>(_context);
        public IRepository<LoyaltyType> LoyaltyTypes => _loyaltyTypes ??= new Repository<LoyaltyType>(_context);
        public IRepository<Payroll> Payrolls => _payrollRepository ??= new Repository<Payroll>(_context);
        public IRepository<ProductBatch> ProductBatches => _productBatchRepository ??= new Repository<ProductBatch>(_context);
        public IRepository<QuotationDetail> QuotationDetails => _quotationDetailRepository ??= new Repository<QuotationDetail>(_context);
        public IRepository<PurchaseOrderDetail> PurchaseOrderDetails => _purchaseOrderDetailRepository ??= new Repository<PurchaseOrderDetail>(_context);
        public IRepository<BatchInventory> BatchInventories => _batchInventoryRepository ??= new Repository<BatchInventory>(_context);
        public IRepository<BatchAllocation> BatchAllocations => _batchAllocationRepository ??= new Repository<BatchAllocation>(_context);
        public IRepository<BatchExpiryAlert> BatchExpiryAlerts => _batchExpiryAlertRepository ??= new Repository<BatchExpiryAlert>(_context);
        public IRepository<BatchQualityControl> BatchQualityControls => _batchQualityControlRepository ??= new Repository<BatchQualityControl>(_context);
        public IRepository<BatchTransferLog> BatchTransferLogs => _batchTransferLogRepository ??= new Repository<BatchTransferLog>(_context);
        public IRepository<CycleCount> CycleCounts => _cycleCountRepository ??= new Repository<CycleCount>(_context);
        public IRepository<CycleCountDetail> CycleCountDetails => _cycleCountDetailRepository ??= new Repository<CycleCountDetail>(_context);
        public IRepository<GeneralLedger> GeneralLedgers => _generalLedgerRepository ??= new Repository<GeneralLedger>(_context);
        public IRepository<GrnDetail> GrnDetails => _grnDetailRepository ??= new Repository<GrnDetail>(_context);
        public IRepository<ChartOfAccount> ChartOfAccounts => _chartOfAccountRepository ??= new Repository<ChartOfAccount>(_context);
        public IRepository<StockTransfer> StockTransfers => _stockTransferRepository ??= new Repository<StockTransfer>(_context);
        public IRepository<StockTransferDetail> StockTransferDetails => _stockTransferDetailRepository ??= new Repository<StockTransferDetail>(_context);
        public IRepository<AuditLog> AuditLogs => _auditLogRepository ??= new Repository<AuditLog>(_context);

        public IRepository<Product> PProduct => _Product ??= new Repository<Product>(_context);

        public IRepository<Role> Roles => _roleRepository ??= new Repository<Role>(_context);
        public IRepository<Menu> Menus => _menuRepository ??= new Repository<Menu>(_context);
        public IRepository<RoleMenu> RoleMenus => _roleMenuRepository ??= new Repository<RoleMenu>(_context);
        public IRepository<UnitOfMeasure> UnitOfMeasures => _unitOfMeasureRepository ??= new Repository<UnitOfMeasure>(_context);
        public IRepository<StockAdjustment> StockAdjustments => _stockAdjustmentRepository ??= new Repository<StockAdjustment>(_context);
        public IRepository<StockAdjustmentDetail> StockAdjustmentDetails => _stockAdjustmentDetailRepository ??= new Repository<StockAdjustmentDetail>(_context);

        public IRepository<ProductVariant> ProductVariants => _productVariantRepository ??= new Repository<ProductVariant>(_context);
        public IRepository<PurchaseInvoice> PurchaseInvoices => _purchaseInvoiceRepository ??= new Repository<PurchaseInvoice>(_context);
        public IRepository<PurchaseInvoiceDetail> PurchaseInvoiceDetails => _purchaseInvoiceDetailRepository ??= new Repository<PurchaseInvoiceDetail>(_context);
        public IRepository<AccountLedger> AccountLedgers => _accountLedgerRepository ??= new Repository<AccountLedger>(_context);
        public IRepository<Voucher> Vouchers => _voucherRepository ??= new Repository<Voucher>(_context);
        public IRepository<VoucherLine> VoucherLines => _voucherLineRepository ??= new Repository<VoucherLine>(_context);
        public IRepository<BillOfMaterial> BillOfMaterials => _billOfMaterialsRepository ??= new Repository<BillOfMaterial>(_context);
        public IRepository<ProductionEntry> ProductionEntries => _productionEntryRepository ??= new Repository<ProductionEntry>(_context);
        public IRepository<ReportCatalog> ReportCatalogs => _reportCatalogRepository ??= new Repository<ReportCatalog>(_context);
        public IRepository<AccountSetup> AccountSetups => _accountSetupRepository ??= new Repository<AccountSetup>(_context);
        public IRepository<PricingTemplate> PricingTemplates => _pricingTemplateRepository ??= new Repository<PricingTemplate>(_context);
        public IRepository<CashierShift> CashierShifts => _cashierShiftRepository ??= new Repository<CashierShift>(_context);

        #endregion

        #region Save Changes
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
        #endregion

        #region Transactions
        public async Task<bool> BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
            return _transaction != null;
        }

        public async Task<bool> CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction?.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await RollbackTransactionAsync();
                throw new Exception("Transaction commit failed", ex);
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task<bool> RollbackTransactionAsync()
        {
            try
            {
                await _transaction?.RollbackAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Transaction rollback failed", ex);
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task ExecuteStrategyAsync(Func<Task> action)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await action();
            });
        }

        public async Task<T> ExecuteStrategyAsync<T>(Func<Task<T>> action)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                return await action();
            });
        }
        #endregion

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}
