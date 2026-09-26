using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DataBaseLayer.Models;

public partial class RetailDbContext : DbContext
{
    public RetailDbContext()
    {
    }

    public RetailDbContext(DbContextOptions<RetailDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountLedger> AccountLedgers { get; set; }

    public virtual DbSet<AccountSetup> AccountSetups { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BackgroundJob> BackgroundJobs { get; set; }

    public virtual DbSet<BackgroundJobLog> BackgroundJobLogs { get; set; }

    public virtual DbSet<BatchAllocation> BatchAllocations { get; set; }

    public virtual DbSet<BatchExpiryAlert> BatchExpiryAlerts { get; set; }

    public virtual DbSet<BatchInventory> BatchInventories { get; set; }

    public virtual DbSet<BatchQualityControl> BatchQualityControls { get; set; }

    public virtual DbSet<BatchTransferLog> BatchTransferLogs { get; set; }

    public virtual DbSet<BillOfMaterial> BillOfMaterials { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<ChartOfAccount> ChartOfAccounts { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerAddress> CustomerAddresses { get; set; }

    public virtual DbSet<CustomerGroup> CustomerGroups { get; set; }

    public virtual DbSet<CycleCount> CycleCounts { get; set; }

    public virtual DbSet<CycleCountDetail> CycleCountDetails { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeFingerprint> EmployeeFingerprints { get; set; }

    public virtual DbSet<EmployeeShift> EmployeeShifts { get; set; }

    public virtual DbSet<GeneralLedger> GeneralLedgers { get; set; }

    public virtual DbSet<GoodsReceiptNote> GoodsReceiptNotes { get; set; }

    public virtual DbSet<GrnDetail> GrnDetails { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<LoyaltyPoint> LoyaltyPoints { get; set; }

    public virtual DbSet<LoyaltyProgram> LoyaltyPrograms { get; set; }

    public virtual DbSet<LoyaltyType> LoyaltyTypes { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<Postransaction> Postransactions { get; set; }

    public virtual DbSet<PostransactionDetail> PostransactionDetails { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductBatch> ProductBatches { get; set; }

    public virtual DbSet<ProductVariant> ProductVariants { get; set; }

    public virtual DbSet<ProductionEntry> ProductionEntries { get; set; }

    public virtual DbSet<Promotion> Promotions { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

    public virtual DbSet<Quotation> Quotations { get; set; }

    public virtual DbSet<QuotationDetail> QuotationDetails { get; set; }

    public virtual DbSet<ReportCatalog> ReportCatalogs { get; set; }

    public virtual DbSet<Return> Returns { get; set; }

    public virtual DbSet<ReturnDetail> ReturnDetails { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleMenu> RoleMenus { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleDetail> SaleDetails { get; set; }

    public virtual DbSet<Shop> Shops { get; set; }

    public virtual DbSet<StockAdjustment> StockAdjustments { get; set; }

    public virtual DbSet<StockAdjustmentDetail> StockAdjustmentDetails { get; set; }

    public virtual DbSet<StockMovement> StockMovements { get; set; }

    public virtual DbSet<StockTransfer> StockTransfers { get; set; }

    public virtual DbSet<StockTransferDetail> StockTransferDetails { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }

    public virtual DbSet<UnitOfMeasureConversion> UnitOfMeasureConversions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Voucher> Vouchers { get; set; }

    public virtual DbSet<VoucherLine> VoucherLines { get; set; }

    public virtual DbSet<PricingTemplate> PricingTemplates { get; set; }

    public virtual DbSet<CashierShift> CashierShifts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=IT-DEPT34;Database=RT_Solution_db;User=sa;Password=123;MultipleActiveResultSets=True;Connection Timeout=600;Encrypt=false;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountLedger>(entity =>
        {
            entity.HasKey(e => e.LedgerId);

            entity.Property(e => e.AccountNumber).HasMaxLength(50);
            entity.Property(e => e.Balance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Credit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Debit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TransactionDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.AccountLedgers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_AccountLedgers_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.AccountLedgers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_AccountLedgers_Shops");
        });

        modelBuilder.Entity<AccountSetup>(entity =>
        {
            entity.HasKey(e => e.SetupId).HasName("PK__AccountS__C9C734D318C0B195");

            entity.ToTable("AccountSetup");

            entity.HasIndex(e => e.AccountKey, "UQ__AccountS__B914BFF09C48C17F").IsUnique();

            entity.Property(e => e.AccountKey)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Account).WithMany(p => p.AccountSetups)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountSetup_ChartOfAccounts");

            entity.HasOne(d => d.Company).WithMany(p => p.AccountSetups)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_AccountSetup_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.AccountSetups)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_AccountSetup_Shops");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69261C48020ECF");

            entity.ToTable("Attendance");

            entity.HasIndex(e => new { e.EmployeeId, e.AttendanceDate }, "UQ__Attendan__77AAB76FC0E91AB2").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Absent");
            entity.Property(e => e.WorkingHours).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Attendance_Companies");

            entity.HasOne(d => d.Employee).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Attendanc__Emplo__16CE6296");

            entity.HasOne(d => d.Location).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK__Attendanc__Locat__17C286CF");

            entity.HasOne(d => d.Shop).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Attendance_Shops");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AuditLog__5E548648D875D4A0");

            entity.HasIndex(e => e.CreatedAt, "IX_AuditLogs_CreatedAt");

            entity.HasIndex(e => e.TableName, "IX_AuditLogs_TableName");

            entity.Property(e => e.Action).HasMaxLength(255);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(50)
                .HasColumnName("IPAddress");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TableName).HasMaxLength(255);

            entity.HasOne(d => d.Company).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_AuditLogs_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_AuditLogs_Shops");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AuditLogs__UserI__6501FCD8");
        });

        modelBuilder.Entity<BackgroundJob>(entity =>
        {
            entity.HasKey(e => e.JobId);

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CronExpression).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JobName).HasMaxLength(150);
            entity.Property(e => e.LastRun).HasColumnType("datetime");
            entity.Property(e => e.NextRun).HasColumnType("datetime");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.BackgroundJobs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BackgroundJobs_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.BackgroundJobs)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BackgroundJobs_Shops");
        });

        modelBuilder.Entity<BackgroundJobLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ExecutedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.JobName).HasMaxLength(150);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.BackgroundJobLogs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BackgroundJobLogs_Companies");

            entity.HasOne(d => d.Job).WithMany(p => p.BackgroundJobLogs)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_BackgroundJobLogs_BackgroundJobs");

            entity.HasOne(d => d.Shop).WithMany(p => p.BackgroundJobLogs)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BackgroundJobLogs_Shops");
        });

        modelBuilder.Entity<BatchAllocation>(entity =>
        {
            entity.HasKey(e => e.AllocationId).HasName("PK__BatchAll__B3C6D64B1B8D1D44");

            entity.Property(e => e.AllocatedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.FulfilledQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Allocated");

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchAllocations)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchAllo__Batch__51EF2864");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchAllocations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BatchAllocations_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.BatchAllocations)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BatchAllocations_Shops");
        });

        modelBuilder.Entity<BatchExpiryAlert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__BatchExp__EBB16A8D845B2AF9");

            entity.HasIndex(e => e.IsResolved, "IX_BatchExpiryAlerts_IsResolved");

            entity.Property(e => e.AlertDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.AlertType).HasMaxLength(50);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ResolvedAction).HasMaxLength(255);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchExpiryAlerts)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchExpi__Batch__4A4E069C");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchExpiryAlerts)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BatchExpiryAlerts_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.BatchExpiryAlerts)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchExpi__Locat__4B422AD5");

            entity.HasOne(d => d.Shop).WithMany(p => p.BatchExpiryAlerts)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BatchExpiryAlerts_Shops");
        });

        modelBuilder.Entity<BatchInventory>(entity =>
        {
            entity.HasKey(e => e.BatchInventoryId).HasName("PK__BatchInv__BADE8077058B460B");

            entity.ToTable("BatchInventory");

            entity.HasIndex(e => e.LocationId, "IX_BatchInventory_LocationId");

            entity.HasIndex(e => new { e.BatchId, e.LocationId }, "UQ__BatchInv__332A2410B55AE28A").IsUnique();

            entity.Property(e => e.AvailableQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DamagedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReservedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchInventories)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__BatchInve__Batch__571DF1D5");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchInventories)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BatchInventory_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.BatchInventories)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchInve__Locat__5812160E");

            entity.HasOne(d => d.Shop).WithMany(p => p.BatchInventories)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BatchInventory_Shops");
        });

        modelBuilder.Entity<BatchQualityControl>(entity =>
        {
            entity.HasKey(e => e.Qcid).HasName("PK__BatchQua__DC29BFB2B88DD7C4");

            entity.ToTable("BatchQualityControl");

            entity.Property(e => e.Qcid).HasColumnName("QCId");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.InspectionDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchQualityControls)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchQual__Batch__3B0BC30C");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchQualityControls)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BatchQualityControl_Companies");

            entity.HasOne(d => d.InspectedByNavigation).WithMany(p => p.BatchQualityControls)
                .HasForeignKey(d => d.InspectedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchQual__Inspe__3CF40B7E");

            entity.HasOne(d => d.Location).WithMany(p => p.BatchQualityControls)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchQual__Locat__3BFFE745");

            entity.HasOne(d => d.Shop).WithMany(p => p.BatchQualityControls)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BatchQualityControl_Shops");
        });

        modelBuilder.Entity<BatchTransferLog>(entity =>
        {
            entity.HasKey(e => e.TransferId).HasName("PK__BatchTra__9549009160AABDDC");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TransferDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TransferReason).HasMaxLength(100);

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchTransferLogs)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchTran__Batch__41B8C09B");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchTransferLogs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BatchTransferLogs_Companies");

            entity.HasOne(d => d.FromLocation).WithMany(p => p.BatchTransferLogFromLocations)
                .HasForeignKey(d => d.FromLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchTran__FromL__42ACE4D4");

            entity.HasOne(d => d.Shop).WithMany(p => p.BatchTransferLogs)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BatchTransferLogs_Shops");

            entity.HasOne(d => d.ToLocation).WithMany(p => p.BatchTransferLogToLocations)
                .HasForeignKey(d => d.ToLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchTran__ToLoc__43A1090D");

            entity.HasOne(d => d.TransferredByNavigation).WithMany(p => p.BatchTransferLogs)
                .HasForeignKey(d => d.TransferredBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BatchTran__Trans__44952D46");
        });

        modelBuilder.Entity<BillOfMaterial>(entity =>
        {
            entity.HasKey(e => e.Bomid).HasName("PK__BillOfMa__CA12FC9B72E8394F");

            entity.HasIndex(e => e.ComponentProductId, "IX_BOM_ComponentProductId");

            entity.HasIndex(e => e.ParentProductId, "IX_BOM_ParentProductId");

            entity.Property(e => e.Bomid).HasColumnName("BOMId");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.BillOfMaterials)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_BillOfMaterials_Companies");

            entity.HasOne(d => d.ComponentProduct).WithMany(p => p.BillOfMaterialComponentProducts)
                .HasForeignKey(d => d.ComponentProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOM_ComponentProduct");

            entity.HasOne(d => d.ParentProduct).WithMany(p => p.BillOfMaterialParentProducts)
                .HasForeignKey(d => d.ParentProductId)
                .HasConstraintName("FK_BOM_ParentProduct");

            entity.HasOne(d => d.Shop).WithMany(p => p.BillOfMaterials)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_BillOfMaterials_Shops");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A0B2FB0F361");

            entity.HasIndex(e => e.CategoryCode, "UQ__Categori__371BA9550DDDBF42").IsUnique();

            entity.Property(e => e.CategoryCode).HasMaxLength(50);
            entity.Property(e => e.CategoryName).HasMaxLength(255);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.Categories)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Categories_Companies");

            entity.HasOne(d => d.ParentCategory).WithMany(p => p.InverseParentCategory)
                .HasForeignKey(d => d.ParentCategoryId)
                .HasConstraintName("FK__Categorie__Paren__36B12243");

            entity.HasOne(d => d.Shop).WithMany(p => p.Categories)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Categories_Shops");
        });

        modelBuilder.Entity<ChartOfAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__ChartOfA__349DA5A6674048E0");

            entity.HasIndex(e => e.AccountCode, "UQ__ChartOfA__38D0C56A35F8FD84").IsUnique();

            entity.Property(e => e.AccountCode).HasMaxLength(50);
            entity.Property(e => e.AccountName).HasMaxLength(255);
            entity.Property(e => e.AccountType).HasMaxLength(50);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CurrentBalance)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OpeningBalance)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ParentAccountNo).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.ChartOfAccounts)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ChartOfAccounts_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.ChartOfAccounts)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ChartOfAccounts_Shops");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CompanyCode).HasMaxLength(50);
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.TaxNumber).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D8B052CADA");

            entity.HasIndex(e => e.CustomerCode, "IX_Customers_CustomerCode");

            entity.HasIndex(e => e.CustomerGroupId, "IX_Customers_CustomerGroupId");

            entity.HasIndex(e => e.CustomerName, "IX_Customers_CustomerName");

            entity.HasIndex(e => e.IsActive, "IX_Customers_IsActive");

            entity.HasIndex(e => e.CustomerCode, "UQ__Customer__066785212F178CCE").IsUnique();

            entity.Property(e => e.AlternatePhone).HasMaxLength(20);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CreditLimit)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CustomerCode).HasMaxLength(50);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.CustomerType)
                .HasMaxLength(50)
                .HasDefaultValue("Retail");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LoyaltyPoints).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.LoyaltyTier)
                .HasMaxLength(50)
                .HasDefaultValue("Bronze");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.PreferredLanguage).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.TaxId).HasMaxLength(50);
            entity.Property(e => e.TotalPurchases).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.Customers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Customers_Companies");

            entity.HasOne(d => d.CustomerGroup).WithMany(p => p.Customers)
                .HasForeignKey(d => d.CustomerGroupId)
                .HasConstraintName("FK_Customers_CustomerGroups");

            entity.HasOne(d => d.Shop).WithMany(p => p.Customers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Customers_Shops");
        });

        modelBuilder.Entity<CustomerAddress>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("PK__Customer__091C2AFB3CCD74B6");

            entity.Property(e => e.AddressLine1).HasMaxLength(255);
            entity.Property(e => e.AddressLine2).HasMaxLength(255);
            entity.Property(e => e.AddressType).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.IsDefault).HasDefaultValue(false);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.State).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.CustomerAddresses)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CustomerAddresses_Companies");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerAddresses)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__CustomerA__Custo__29221CFB");

            entity.HasOne(d => d.Shop).WithMany(p => p.CustomerAddresses)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_CustomerAddresses_Shops");
        });

        modelBuilder.Entity<CustomerGroup>(entity =>
        {
            entity.HasIndex(e => e.CompanyId, "IX_CustomerGroups_CompanyId");

            entity.HasIndex(e => e.ShopId, "IX_CustomerGroups_ShopId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.GroupName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.CustomerGroups)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CustomerGroups_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.CustomerGroups)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_CustomerGroups_Shops");
        });

        modelBuilder.Entity<CycleCount>(entity =>
        {
            entity.HasKey(e => e.CycleCountId).HasName("PK__CycleCou__A4189B31F5462F57");

            entity.HasIndex(e => e.CycleCountNumber, "UQ__CycleCou__2888CBAFC970BA0A").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CountDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CycleCountNumber).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("In Progress");

            entity.HasOne(d => d.Company).WithMany(p => p.CycleCounts)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CycleCounts_Companies");

            entity.HasOne(d => d.CompletedByNavigation).WithMany(p => p.CycleCountCompletedByNavigations)
                .HasForeignKey(d => d.CompletedBy)
                .HasConstraintName("FK__CycleCoun__Compl__70DDC3D8");

            entity.HasOne(d => d.Location).WithMany(p => p.CycleCounts)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CycleCoun__Locat__6EF57B66");

            entity.HasOne(d => d.Shop).WithMany(p => p.CycleCounts)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_CycleCounts_Shops");

            entity.HasOne(d => d.StartedByNavigation).WithMany(p => p.CycleCountStartedByNavigations)
                .HasForeignKey(d => d.StartedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CycleCoun__Start__6FE99F9F");
        });

        modelBuilder.Entity<CycleCountDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__CycleCou__135C316D64C32F09");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Batch).WithMany(p => p.CycleCountDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__CycleCoun__Batch__75A278F5");

            entity.HasOne(d => d.Company).WithMany(p => p.CycleCountDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CycleCountDetails_Companies");

            entity.HasOne(d => d.CycleCount).WithMany(p => p.CycleCountDetails)
                .HasForeignKey(d => d.CycleCountId)
                .HasConstraintName("FK__CycleCoun__Cycle__73BA3083");

            entity.HasOne(d => d.Product).WithMany(p => p.CycleCountDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CycleCoun__Produ__74AE54BC");

            entity.HasOne(d => d.Shop).WithMany(p => p.CycleCountDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_CycleCountDetails_Shops");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11AD3D3124");

            entity.HasIndex(e => e.EmployeeCode, "IX_Employees_EmployeeCode");

            entity.HasIndex(e => e.EmployeeCode, "UQ__Employee__1F64254831D3DD3C").IsUnique();

            entity.Property(e => e.BasicSalary).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.State).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.Employees)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Employees_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.Employees)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK__Employees__Locat__1209AD79");

            entity.HasOne(d => d.ReportingToNavigation).WithMany(p => p.InverseReportingToNavigation)
                .HasForeignKey(d => d.ReportingTo)
                .HasConstraintName("FK__Employees__Repor__11158940");

            entity.HasOne(d => d.Shop).WithMany(p => p.Employees)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Employees_Shops");

            entity.HasOne(d => d.User).WithMany(p => p.Employees)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Employees__UserI__10216507");
        });

        modelBuilder.Entity<EmployeeFingerprint>(entity =>
        {
            entity.HasKey(e => e.FingerprintId);
            entity.ToTable("EmployeeFingerprints");
            entity.Property(e => e.TemplateData).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("(getutcdate())");
            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeFingerprints)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_EmployeeFingerprints_Employees");
        });

        modelBuilder.Entity<EmployeeShift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("PK__Employee__C0A83881D12F911A");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Scheduled");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeShifts)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_EmployeeShifts_Companies");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeShifts)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeS__Emplo__1C873BEC");

            entity.HasOne(d => d.Location).WithMany(p => p.EmployeeShifts)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeS__Locat__1D7B6025");

            entity.HasOne(d => d.Shop).WithMany(p => p.EmployeeShifts)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_EmployeeShifts_Shops");
        });

        modelBuilder.Entity<GeneralLedger>(entity =>
        {
            entity.HasKey(e => e.LedgerId).HasName("PK__GeneralL__AE70E0CFB8C46AD9");

            entity.ToTable("GeneralLedger");

            entity.HasIndex(e => e.TransactionDate, "IX_GeneralLedger_TransactionDate");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Credit)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Debit)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TransactionType).HasMaxLength(50);

            entity.HasOne(d => d.Account).WithMany(p => p.GeneralLedgers)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GeneralLe__Accou__09746778");

            entity.HasOne(d => d.Company).WithMany(p => p.GeneralLedgers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_GeneralLedger_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GeneralLedgers)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GeneralLe__Creat__0A688BB1");

            entity.HasOne(d => d.Shop).WithMany(p => p.GeneralLedgers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_GeneralLedger_Shops");
        });

        modelBuilder.Entity<GoodsReceiptNote>(entity =>
        {
            entity.HasKey(e => e.GrnId).HasName("PK__GoodsRec__D0C4B98A65A85452");

            entity.HasIndex(e => e.GrnNumber, "IX_GoodsReceiptNotes_GrnNumber");

            entity.HasIndex(e => e.GrnNumber, "UQ__GoodsRec__24E0A9FC1DACDB82").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.GrnNumber).HasMaxLength(50);
            entity.Property(e => e.ReceiptDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Company).WithMany(p => p.GoodsReceiptNotes)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_GoodsReceiptNotes_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.GoodsReceiptNotes)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GoodsRece__Locat__1332DBDC");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.GoodsReceiptNotes)
                .HasForeignKey(d => d.PurchaseOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GoodsRece__Purch__123EB7A3");

            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.GoodsReceiptNoteReceivedByNavigations)
                .HasForeignKey(d => d.ReceivedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GoodsRece__Recei__14270015");

            entity.HasOne(d => d.Shop).WithMany(p => p.GoodsReceiptNotes)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_GoodsReceiptNotes_Shops");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.GoodsReceiptNoteVerifiedByNavigations)
                .HasForeignKey(d => d.VerifiedBy)
                .HasConstraintName("FK__GoodsRece__Verif__151B244E");
        });

        modelBuilder.Entity<GrnDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__GrnDetai__135C316D0304D668");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.OrderedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReceivedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RejectedQuantity)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Batch).WithMany(p => p.GrnDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__GrnDetail__Batch__1AD3FDA4");

            entity.HasOne(d => d.Company).WithMany(p => p.GrnDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_GrnDetails_Companies");

            entity.HasOne(d => d.Grn).WithMany(p => p.GrnDetails)
                .HasForeignKey(d => d.GrnId)
                .HasConstraintName("FK__GrnDetail__GrnId__18EBB532");

            entity.HasOne(d => d.Product).WithMany(p => p.GrnDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GrnDetail__Produ__19DFD96B");

            entity.HasOne(d => d.Shop).WithMany(p => p.GrnDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_GrnDetails_Shops");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK__Inventor__F5FDE6B37BFDEA8F");

            entity.ToTable("Inventory");

            entity.HasIndex(e => e.LocationId, "IX_Inventory_LocationId");

            entity.HasIndex(e => new { e.LocationId, e.ProductId }, "IX_Inventory_LocationId_ProductId");

            entity.HasIndex(e => e.ProductId, "IX_Inventory_ProductId");

            entity.HasIndex(e => new { e.ProductId, e.LocationId }, "UQ__Inventor__DA732C852F932EB4").IsUnique();

            entity.Property(e => e.AvailableQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BinLocation).HasMaxLength(255);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DamagedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReservedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TotalQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Inventory_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Locat__628FA481");

            entity.HasOne(d => d.Product).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Produ__619B8048");

            entity.HasOne(d => d.Shop).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Inventory_Shops");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__Invoices__D796AAB59E4AC1E5");

            entity.HasIndex(e => e.InvoiceNumber, "IX_Invoices_InvoiceNumber");

            entity.HasIndex(e => e.InvoiceNumber, "UQ__Invoices__D776E98127DB0E19").IsUnique();

            entity.Property(e => e.AmountPaid)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.BalanceDue).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DiscountAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.InvoiceDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Draft");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Invoices_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoices__Create__756D6ECB");

            entity.HasOne(d => d.Customer).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Invoices__Custom__73852659");

            entity.HasOne(d => d.Location).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoices__Locati__74794A92");

            entity.HasOne(d => d.Shop).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Invoices_Shops");

            entity.HasOne(d => d.Transaction).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK__Invoices__Transa__72910220");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__Location__E7FEA4979D73D790");

            entity.HasIndex(e => e.IsActive, "IX_Locations_IsActive");

            entity.HasIndex(e => e.LocationCode, "UQ__Location__DDB144D55938CEA5").IsUnique();

            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.LocationCode).HasMaxLength(50);
            entity.Property(e => e.LocationName).HasMaxLength(255);
            entity.Property(e => e.LocationType).HasMaxLength(50);
            entity.Property(e => e.Longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.Locations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Locations_Companies");

            entity.HasOne(d => d.Manager).WithMany(p => p.Locations)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__Locations__Manag__300424B4");

            entity.HasOne(d => d.ParentLocation).WithMany(p => p.InverseParentLocation)
                .HasForeignKey(d => d.ParentLocationId)
                .HasConstraintName("FK__Locations__Paren__2F10007B");

            entity.HasOne(d => d.Shop).WithMany(p => p.Locations)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Locations_Shops");
        });

        modelBuilder.Entity<LoyaltyPoint>(entity =>
        {
            entity.HasKey(e => e.PointsId).HasName("PK__LoyaltyP__C439D852475F0C7E");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PointsEarned).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PointsRedeemed)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TransactionType).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.LoyaltyPoints)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_LoyaltyPoints_Companies");

            entity.HasOne(d => d.Customer).WithMany(p => p.LoyaltyPointsNavigation)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoyaltyPo__Custo__345EC57D");

            entity.HasOne(d => d.Shop).WithMany(p => p.LoyaltyPoints)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_LoyaltyPoints_Shops");

            entity.HasOne(d => d.Transaction).WithMany(p => p.LoyaltyPoints)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK__LoyaltyPo__Trans__3552E9B6");
        });

        modelBuilder.Entity<LoyaltyProgram>(entity =>
        {
            entity.HasKey(e => e.ProgramId).HasName("PK__LoyaltyP__75256058DC09CF04");

            entity.ToTable("LoyaltyProgram");

            entity.HasIndex(e => e.CustomerGroupId, "IX_LoyaltyProgram_CustomerGroupId");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PointsPerRupee).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProgramName).HasMaxLength(255);
            entity.Property(e => e.RewardValue).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Tier).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.LoyaltyPrograms)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_LoyaltyProgram_Companies");

            entity.HasOne(d => d.CustomerGroup).WithMany(p => p.LoyaltyPrograms).HasForeignKey(d => d.CustomerGroupId);

            entity.HasOne(d => d.LoyaltyType).WithMany(p => p.LoyaltyPrograms)
                .HasForeignKey(d => d.LoyaltyTypeId)
                .HasConstraintName("FK_LoyaltyProgram_LoyaltyType");

            entity.HasOne(d => d.Shop).WithMany(p => p.LoyaltyPrograms)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_LoyaltyProgram_Shops");
        });

        modelBuilder.Entity<LoyaltyType>(entity =>
        {
            entity.ToTable("LoyaltyType");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TypeName).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.LoyaltyTypes)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_LoyaltyType_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.LoyaltyTypes)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_LoyaltyType_Shops");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__Menus__C99ED2301FBF4190");

            entity.Property(e => e.ActionName).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuName).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.Menus)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Menus_Companies");

            entity.HasOne(d => d.ParentMenu).WithMany(p => p.InverseParentMenu)
                .HasForeignKey(d => d.ParentMenuId)
                .HasConstraintName("FK_Menus_ParentMenu");

            entity.HasOne(d => d.Shop).WithMany(p => p.Menus)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Menus_Shops");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A38792788DA");

            entity.HasIndex(e => e.PaymentNumber, "UQ__Payments__E2C1723BF18537FE").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.PaymentNumber).HasMaxLength(50);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.Payments)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Payments_Companies");

            entity.HasOne(d => d.Customer).WithMany(p => p.Payments)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Payments__Custom__7C1A6C5A");

            entity.HasOne(d => d.Invoice).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK__Payments__Invoic__7B264821");

            entity.HasOne(d => d.RecordedByNavigation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.RecordedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payments__Record__7D0E9093");

            entity.HasOne(d => d.Shop).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Payments_Shops");
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__Payroll__99DFC6726940528E");

            entity.ToTable("Payroll");

            entity.HasIndex(e => new { e.EmployeeId, e.PayrollMonth }, "UQ__Payroll__C715BD30B0496DDF").IsUnique();

            entity.Property(e => e.Allowances)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Deductions)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.GrossSalary).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Hra)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("HRA");
            entity.Property(e => e.NetSalary).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TaxDeduction)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Payroll_Companies");

            entity.HasOne(d => d.Employee).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payroll__Employe__2704CA5F");

            entity.HasOne(d => d.Shop).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Payroll_Shops");
        });

        modelBuilder.Entity<Postransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__POSTrans__55433A6BA9E2E115");

            entity.ToTable("POSTransactions");

            entity.HasIndex(e => e.TransactionDate, "IX_POSTransactions_TransactionDate");

            entity.HasIndex(e => e.TransactionNumber, "UQ__POSTrans__E733A2BFE77F7B43").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.DiscountAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.FinalAmount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.SubTotal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TaxAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TerminalId).HasMaxLength(50);
            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TransactionNumber).HasMaxLength(50);
            entity.Property(e => e.TransactionType).HasMaxLength(50);

            entity.HasOne(d => d.Cashier).WithMany(p => p.Postransactions)
                .HasForeignKey(d => d.CashierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__POSTransa__Cashi__531856C7");

            entity.HasOne(d => d.Company).WithMany(p => p.Postransactions)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_POSTransactions_Companies");

            entity.HasOne(d => d.Customer).WithMany(p => p.Postransactions)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__POSTransa__Custo__5224328E");

            entity.HasOne(d => d.Location).WithMany(p => p.Postransactions)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__POSTransa__Locat__51300E55");

            entity.HasOne(d => d.Shop).WithMany(p => p.Postransactions)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_POSTransactions_Shops");
        });

        modelBuilder.Entity<PostransactionDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__POSTrans__135C316D31055150");

            entity.ToTable("POSTransactionDetails");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Discount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Batch).WithMany(p => p.PostransactionDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__POSTransa__Batch__58D1301D");

            entity.HasOne(d => d.Company).WithMany(p => p.PostransactionDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_POSTransactionDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.PostransactionDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__POSTransa__Produ__57DD0BE4");

            entity.HasOne(d => d.Shop).WithMany(p => p.PostransactionDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_POSTransactionDetails_Shops");

            entity.HasOne(d => d.Transaction).WithMany(p => p.PostransactionDetails)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK__POSTransa__Trans__56E8E7AB");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6CD8C2B75E9");

            entity.HasIndex(e => e.Barcode, "IX_Products_Barcode");

            entity.HasIndex(e => e.CategoryId, "IX_Products_CategoryId");

            entity.HasIndex(e => e.IsActive, "IX_Products_IsActive");

            entity.HasIndex(e => e.Sku, "IX_Products_SKU").IsUnique();

            entity.HasIndex(e => e.ProductCode, "UQ__Products__2F4E024F8E4B202B").IsUnique();

            entity.HasIndex(e => e.Sku, "UQ__Products__CA1ECF0D2ACB8120").IsUnique();

            entity.Property(e => e.Barcode).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CostPrice).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxDiscount).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MinMargin).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Multiplier)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.ProductName).HasMaxLength(255);
            entity.Property(e => e.ProductType)
                .HasMaxLength(50)
                .HasDefaultValue("Standard");
            entity.Property(e => e.ReorderLevel).HasDefaultValue(10);
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");
            entity.Property(e => e.TrackBatches).HasDefaultValue(true);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__Catego__412EB0B6");

            entity.HasOne(d => d.Company).WithMany(p => p.Products)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Products_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.Products)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Products_Shops");
        });

        modelBuilder.Entity<ProductBatch>(entity =>
        {
            entity.HasKey(e => e.BatchId).HasName("PK__ProductB__5D55CE586456FFD9");

            entity.HasIndex(e => e.ExpiryDate, "IX_ProductBatches_ExpiryDate");

            entity.HasIndex(e => e.Status, "IX_ProductBatches_Status");

            entity.HasIndex(e => new { e.ProductId, e.BatchNumber }, "UQ__ProductB__6B8A581A7ABEA541").IsUnique();

            entity.Property(e => e.BatchNumber).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CostPriceAtBatch).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ReceivingDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");
            entity.Property(e => e.SupplierLotNumber).HasMaxLength(100);
            entity.Property(e => e.TotalQuantityReceived).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.ProductBatches)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ProductBatches_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductBatches)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductBa__Produ__4E88ABD4");

            entity.HasOne(d => d.Shop).WithMany(p => p.ProductBatches)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ProductBatches_Shops");
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasKey(e => e.VariantId).HasName("PK__ProductV__0EA233847C75420A");

            entity.HasIndex(e => e.ProductId, "IX_ProductVariants_ProductId");

            entity.HasIndex(e => e.VariantSku, "UQ__ProductV__E55CDF9774A11368").IsUnique();

            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.VariantBarcode).HasMaxLength(100);
            entity.Property(e => e.VariantCostPrice).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.VariantName).HasMaxLength(255);
            entity.Property(e => e.VariantSellingPrice).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.VariantSku)
                .HasMaxLength(100)
                .HasColumnName("VariantSKU");
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.ProductVariants)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ProductVariants_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductVariants)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__ProductVa__Produ__46E78A0C");

            entity.HasOne(d => d.Shop).WithMany(p => p.ProductVariants)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ProductVariants_Shops");
        });

        modelBuilder.Entity<ProductionEntry>(entity =>
        {
            entity.HasKey(e => e.ProductionId).HasName("PK__Producti__D5D9A2D5911F75D9");

            entity.HasIndex(e => e.ProductId, "IX_PE_ProductId");

            entity.HasIndex(e => e.ProductionDate, "IX_PE_ProductionDate");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ProductionDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ProductionNumber).HasMaxLength(50);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Batch).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Production_Batch");

            entity.HasOne(d => d.Company).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ProductionEntries_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Production_User");

            entity.HasOne(d => d.Location).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Production_Location");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Production_Product");

            entity.HasOne(d => d.Shop).WithMany(p => p.ProductionEntries)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ProductionEntries_Shops");
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.HasKey(e => e.PromotionId).HasName("PK__Promotio__52C42FCF046BEC93");

            entity.HasIndex(e => e.PromotionCode, "IX_Promotions_PromotionCode");

            entity.HasIndex(e => e.PromotionCode, "UQ__Promotio__A617E4B6CB03B118").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CurrentUses).HasDefaultValue(0);
            entity.Property(e => e.DiscountType).HasMaxLength(50);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxDiscount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.MinimumPurchase).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PromotionCode).HasMaxLength(50);
            entity.Property(e => e.PromotionName).HasMaxLength(255);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.Promotions)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Promotions_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.Promotions)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Promotions_Shops");
        });

        modelBuilder.Entity<PurchaseInvoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId);

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.PaidAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_PurchaseInvoices_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_Location");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.PurchaseOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_PurchaseOrder");

            entity.HasOne(d => d.Shop).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_PurchaseInvoices_Shops");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_Supplier");
        });

        modelBuilder.Entity<PurchaseInvoiceDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId);

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseInvoiceDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_PurchaseInvoiceDetails_Companies");

            entity.HasOne(d => d.Invoice).WithMany(p => p.PurchaseInvoiceDetails)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK_PurchaseInvoiceDetails_Invoice");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseInvoiceDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoiceDetails_Product");

            entity.HasOne(d => d.Shop).WithMany(p => p.PurchaseInvoiceDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_PurchaseInvoiceDetails_Shops");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PurchaseOrderId).HasName("PK__Purchase__036BACA4FD571957");

            entity.HasIndex(e => e.OrderDate, "IX_PurchaseOrders_OrderDate");

            entity.HasIndex(e => e.Ponumber, "IX_PurchaseOrders_PONumber");

            entity.HasIndex(e => e.Postatus, "IX_PurchaseOrders_Status");

            entity.HasIndex(e => e.Ponumber, "UQ__Purchase__69B9A84135D8D3AE").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FreightCost)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Ponumber)
                .HasMaxLength(50)
                .HasColumnName("PONumber");
            entity.Property(e => e.Postatus)
                .HasMaxLength(50)
                .HasDefaultValue("Draft")
                .HasColumnName("POStatus");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TaxAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TaxPercentage).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PurchaseOrderApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__PurchaseO__Appro__06CD04F7");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_PurchaseOrders_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PurchaseOrderCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__Creat__05D8E0BE");

            entity.HasOne(d => d.Location).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__Locat__04E4BC85");

            entity.HasOne(d => d.Shop).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_PurchaseOrders_Shops");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__Suppl__03F0984C");
        });

        modelBuilder.Entity<PurchaseOrderDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__Purchase__135C316DDD28ED3C");

            entity.Property(e => e.BatchNumber).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.DamagedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.QuantityOrdered).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.QuantityReceived).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxPercentage).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_PurchaseOrderDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__Produ__0B91BA14");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK__PurchaseO__Purch__0A9D95DB");

            entity.HasOne(d => d.Shop).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_PurchaseOrderDetails_Shops");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasKey(e => e.QuotationId).HasName("PK__Quotatio__E197529365597B4E");

            entity.HasIndex(e => e.QuotationNumber, "UQ__Quotatio__F3A63C4A0EA5A3B9").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.QuotationDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.QuotationNumber).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Draft");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Quotations_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Quotation__Creat__31B762FC");

            entity.HasOne(d => d.Customer).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Quotation__Custo__2FCF1A8A");

            entity.HasOne(d => d.Location).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Quotation__Locat__30C33EC3");

            entity.HasOne(d => d.Shop).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Quotations_Shops");
        });

        modelBuilder.Entity<QuotationDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__Quotatio__135C316DAFD9ACA8");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Discount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.QuotationDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_QuotationDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.QuotationDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Quotation__Produ__367C1819");

            entity.HasOne(d => d.Quotation).WithMany(p => p.QuotationDetails)
                .HasForeignKey(d => d.QuotationId)
                .HasConstraintName("FK__Quotation__Quota__3587F3E0");

            entity.HasOne(d => d.Shop).WithMany(p => p.QuotationDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_QuotationDetails_Shops");
        });

        modelBuilder.Entity<ReportCatalog>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__ReportCa__D5BD480585E8050C");

            entity.ToTable("ReportCatalog");

            entity.Property(e => e.ActionName)
                .HasMaxLength(100)
                .HasDefaultValue("Index");
            entity.Property(e => e.Category).HasMaxLength(80);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.FilterType)
                .HasMaxLength(60)
                .HasDefaultValue("Date Range");
            entity.Property(e => e.Icon).HasMaxLength(80);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ReportName).HasMaxLength(120);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.ReportCatalogs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ReportCatalog_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.ReportCatalogs)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ReportCatalog_Shops");
        });

        modelBuilder.Entity<Return>(entity =>
        {
            entity.HasKey(e => e.ReturnId).HasName("PK__Returns__F445E9A8C7B997DC");

            entity.HasIndex(e => e.ReturnNumber, "IX_Returns_ReturnNumber");

            entity.HasIndex(e => e.ReturnNumber, "UQ__Returns__2739D7BB6C1DFC6C").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.RefundAmount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.RefundMethod).HasMaxLength(50);
            entity.Property(e => e.ReturnDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ReturnNumber).HasMaxLength(50);
            entity.Property(e => e.ReturnStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ReturnApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__Returns__Approve__6442E2C9");

            entity.HasOne(d => d.Company).WithMany(p => p.Returns)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Returns_Companies");

            entity.HasOne(d => d.Customer).WithMany(p => p.Returns)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Returns__Custome__625A9A57");

            entity.HasOne(d => d.Location).WithMany(p => p.Returns)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Returns__Locatio__6166761E");

            entity.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.ReturnProcessedByNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Returns__Process__634EBE90");

            entity.HasOne(d => d.Sale).WithMany(p => p.Returns)
                .HasForeignKey(d => d.SaleId)
                .HasConstraintName("FK_Returns_Sales");

            entity.HasOne(d => d.Shop).WithMany(p => p.Returns)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Returns_Shops");

            entity.HasOne(d => d.Transaction).WithMany(p => p.Returns)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK__Returns__Transac__607251E5");
        });

        modelBuilder.Entity<ReturnDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__ReturnDe__135C316D65A98E74");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Reason).HasMaxLength(255);
            entity.Property(e => e.RefundPrice).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Batch).WithMany(p => p.ReturnDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__ReturnDet__Batch__690797E6");

            entity.HasOne(d => d.Company).WithMany(p => p.ReturnDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ReturnDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.ReturnDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ReturnDet__Produ__681373AD");

            entity.HasOne(d => d.Return).WithMany(p => p.ReturnDetails)
                .HasForeignKey(d => d.ReturnId)
                .HasConstraintName("FK__ReturnDet__Retur__671F4F74");

            entity.HasOne(d => d.Shop).WithMany(p => p.ReturnDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_ReturnDetails_Shops");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A9F5527BC");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B61600DA0486C").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleName).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.Roles)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Roles_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.Roles)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Roles_Shops");
        });

        modelBuilder.Entity<RoleMenu>(entity =>
        {
            entity.HasKey(e => e.RoleMenuId).HasName("PK__RoleMenu__F86287B6F9900559");

            entity.HasIndex(e => new { e.RoleId, e.MenuId }, "UQ_RoleMenu").IsUnique();

            entity.Property(e => e.CanAdd).HasDefaultValue(false);
            entity.Property(e => e.CanDelete).HasDefaultValue(false);
            entity.Property(e => e.CanEdit).HasDefaultValue(false);
            entity.Property(e => e.CanView).HasDefaultValue(true);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Company).WithMany(p => p.RoleMenus)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_RoleMenus_Companies");

            entity.HasOne(d => d.Menu).WithMany(p => p.RoleMenus)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleMenus_Menus");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleMenus)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleMenus_Roles");

            entity.HasOne(d => d.Shop).WithMany(p => p.RoleMenus)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_RoleMenus_Shops");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__Sales__1EE3C3FF49CD2EE4");

            entity.HasIndex(e => e.CustomerId, "IX_Sales_CustomerId");

            entity.HasIndex(e => e.LocationId, "IX_Sales_LocationId");

            entity.HasIndex(e => e.SaleDate, "IX_Sales_SaleDate");

            entity.HasIndex(e => e.SaleNumber, "UQ__Sales__5C16AF1D0AE87673").IsUnique();

            entity.Property(e => e.AmountPaid)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BalanceDue)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DiscountAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Unpaid");
            entity.Property(e => e.SaleDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SaleNumber).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Completed");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.Sales)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Sales_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Sales)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Users");

            entity.HasOne(d => d.Customer).WithMany(p => p.Sales)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Sales_Customers");

            entity.HasOne(d => d.Location).WithMany(p => p.Sales)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Locations");

            entity.HasOne(d => d.Shop).WithMany(p => p.Sales)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Sales_Shops");
        });

        modelBuilder.Entity<SaleDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__SaleDeta__135C316DFFACB4FC");

            entity.HasIndex(e => e.ProductId, "IX_SaleDetails_ProductId");

            entity.HasIndex(e => e.SaleId, "IX_SaleDetails_SaleId");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.DiscountAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DiscountPercentage)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.TaxAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxPercentage)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Company).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_SaleDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleDetails_Products");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => d.SaleId)
                .HasConstraintName("FK_SaleDetails_Sales");

            entity.HasOne(d => d.Shop).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_SaleDetails_Shops");
        });

        modelBuilder.Entity<Shop>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.ShopCode).HasMaxLength(50);
            entity.Property(e => e.ShopName).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.Shops)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Shops_Companies");
        });

        modelBuilder.Entity<StockAdjustment>(entity =>
        {
            entity.HasKey(e => e.AdjustmentId).HasName("PK__StockAdj__E60DB8932B655CF1");

            entity.HasIndex(e => e.AdjustmentNumber, "IX_StockAdjustments_Number");

            entity.HasIndex(e => e.AdjustmentNumber, "UQ__StockAdj__E2F09BA41D87C275").IsUnique();

            entity.Property(e => e.AdjustmentDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.AdjustmentNumber).HasMaxLength(50);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Completed");

            entity.HasOne(d => d.Company).WithMany(p => p.StockAdjustments)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_StockAdjustments_Companies");

            entity.HasOne(d => d.Location).WithMany(p => p.StockAdjustments)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAdjustments_Locations");

            entity.HasOne(d => d.Shop).WithMany(p => p.StockAdjustments)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_StockAdjustments_Shops");
        });

        modelBuilder.Entity<StockAdjustmentDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__StockAdj__135C316DB897E5D1");

            entity.HasIndex(e => e.ProductId, "IX_StockAdjustmentDetails_Product");

            entity.Property(e => e.AdjustedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.NewQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PreviousQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Reason).HasMaxLength(255);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Adjustment).WithMany(p => p.StockAdjustmentDetails)
                .HasForeignKey(d => d.AdjustmentId)
                .HasConstraintName("FK_StockAdjustmentDetails_Master");

            entity.HasOne(d => d.Batch).WithMany(p => p.StockAdjustmentDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK_StockAdjustmentDetails_Batches");

            entity.HasOne(d => d.Company).WithMany(p => p.StockAdjustmentDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_StockAdjustmentDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.StockAdjustmentDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAdjustmentDetails_Products");

            entity.HasOne(d => d.Shop).WithMany(p => p.StockAdjustmentDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_StockAdjustmentDetails_Shops");
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(e => e.MovementId).HasName("PK__StockMov__D182244673016358");

            entity.HasIndex(e => e.CreatedAt, "IX_StockMovements_CreatedAt");

            entity.HasIndex(e => e.LocationId, "IX_StockMovements_LocationId");

            entity.HasIndex(e => new { e.ProductId, e.LocationId }, "IX_StockMovements_ProductId_LocationId");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.MovementType).HasMaxLength(50);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Batch).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__StockMove__Batch__6754599E");

            entity.HasOne(d => d.Company).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_StockMovements_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockMove__Creat__693CA210");

            entity.HasOne(d => d.Location).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockMove__Locat__68487DD7");

            entity.HasOne(d => d.Product).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockMove__Produ__66603565");

            entity.HasOne(d => d.Shop).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_StockMovements_Shops");
        });

        modelBuilder.Entity<StockTransfer>(entity =>
        {
            entity.HasKey(e => e.TransferId).HasName("PK__StockTra__954900915C928D05");

            entity.HasIndex(e => e.TransferNumber, "UQ__StockTra__02A4FA0D133ED853").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TotalCost).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TransferDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TransferNumber).HasMaxLength(50);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.StockTransferApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__StockTran__Appro__5B78929E");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTransfers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_StockTransfers_Companies");

            entity.HasOne(d => d.FromLocation).WithMany(p => p.StockTransferFromLocations)
                .HasForeignKey(d => d.FromLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockTran__FromL__589C25F3");

            entity.HasOne(d => d.InitiatedByNavigation).WithMany(p => p.StockTransferInitiatedByNavigations)
                .HasForeignKey(d => d.InitiatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockTran__Initi__5A846E65");

            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.StockTransferReceivedByNavigations)
                .HasForeignKey(d => d.ReceivedBy)
                .HasConstraintName("FK__StockTran__Recei__5C6CB6D7");

            entity.HasOne(d => d.Shop).WithMany(p => p.StockTransfers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_StockTransfers_Shops");

            entity.HasOne(d => d.ToLocation).WithMany(p => p.StockTransferToLocations)
                .HasForeignKey(d => d.ToLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockTran__ToLoc__59904A2C");
        });

        modelBuilder.Entity<StockTransferDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__StockTra__135C316DD481FA7C");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UnitCost).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.Batch).WithMany(p => p.StockTransferDetails)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK__StockTran__Batch__61316BF4");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTransferDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_StockTransferDetails_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.StockTransferDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StockTran__Produ__603D47BB");

            entity.HasOne(d => d.Shop).WithMany(p => p.StockTransferDetails)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_StockTransferDetails_Shops");

            entity.HasOne(d => d.Transfer).WithMany(p => p.StockTransferDetails)
                .HasForeignKey(d => d.TransferId)
                .HasConstraintName("FK__StockTran__Trans__5F492382");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__4BE666B4B4938F5B");

            entity.HasIndex(e => e.IsActive, "IX_Suppliers_IsActive");

            entity.HasIndex(e => e.SupplierCode, "IX_Suppliers_SupplierCode");

            entity.HasIndex(e => e.SupplierCode, "UQ__Supplier__44BE981BF501A1DC").IsUnique();

            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ContactPerson).HasMaxLength(255);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CreditLimit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PaymentTerms).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.SupplierCode).HasMaxLength(50);
            entity.Property(e => e.SupplierName).HasMaxLength(255);
            entity.Property(e => e.TaxId).HasMaxLength(50);
            entity.Property(e => e.Website).HasMaxLength(255);

            entity.HasOne(d => d.Account).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_Suppliers_ChartOfAccounts");

            entity.HasOne(d => d.Company).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Suppliers_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Suppliers_Shops");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__SystemSe__54372B1DC5ABFF4A");

            entity.HasIndex(e => e.SettingKey, "UQ__SystemSe__01E719AD49D665A1").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.SettingKey).HasMaxLength(100);
            entity.Property(e => e.SettingType).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.SystemSettings)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_SystemSettings_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.SystemSettings)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_SystemSettings_Shops");
        });

        modelBuilder.Entity<UnitOfMeasure>(entity =>
        {
            entity.HasKey(e => e.UomId).HasName("PK__UnitOfMe__F6F8D47E0B32ECAE");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Multiplier)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UomCode).HasMaxLength(20);
            entity.Property(e => e.UomName).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.UnitOfMeasures)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_UnitOfMeasures_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.UnitOfMeasures)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_UnitOfMeasures_Shops");
        });

        modelBuilder.Entity<UnitOfMeasureConversion>(entity =>
        {
            entity.HasKey(e => e.ConversionId).HasName("PK__UnitOfMe__A7A07E739D59B83B");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.ConversionFactor).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FromUom).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.ToUom).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.UnitOfMeasureConversions)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_UnitOfMeasureConversions_Companies");

            entity.HasOne(d => d.Product).WithMany(p => p.UnitOfMeasureConversions)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UnitOfMeasureConversion_Product");

            entity.HasOne(d => d.Shop).WithMany(p => p.UnitOfMeasureConversions)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_UnitOfMeasureConversions_Shops");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C00A02F0D");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4B17F5454").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534469FB08C").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.Users)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Users_Companies");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_Users_Roles");

            entity.HasOne(d => d.Shop).WithMany(p => p.Users)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Users_Shops");
        });

        modelBuilder.Entity<Voucher>(entity =>
        {
            entity.HasKey(e => e.VoucherId).HasName("PK__Vouchers__3AEE79210BFA98AA");

            entity.HasIndex(e => e.VoucherNumber, "UQ__Vouchers__56C64C1753B7A4B4").IsUnique();

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Reference).HasMaxLength(100);
            entity.Property(e => e.ShopId).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Draft");
            entity.Property(e => e.TotalCredit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalDebit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VoucherNumber).HasMaxLength(50);
            entity.Property(e => e.VoucherType).HasMaxLength(10);

            entity.HasOne(d => d.Company).WithMany(p => p.Vouchers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Vouchers_Companies");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Vouchers)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vouchers_User");

            entity.HasOne(d => d.Shop).WithMany(p => p.Vouchers)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_Vouchers_Shops");
        });

        modelBuilder.Entity<VoucherLine>(entity =>
        {
            entity.HasKey(e => e.LineId).HasName("PK__VoucherL__2EAE652948161FC9");

            entity.Property(e => e.CompanyId).HasDefaultValue(1);
            entity.Property(e => e.Credit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Debit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.ShopId).HasDefaultValue(1);

            entity.HasOne(d => d.Account).WithMany(p => p.VoucherLines)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VoucherLines_Account");

            entity.HasOne(d => d.Company).WithMany(p => p.VoucherLines)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_VoucherLines_Companies");

            entity.HasOne(d => d.Shop).WithMany(p => p.VoucherLines)
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_VoucherLines_Shops");

            entity.HasOne(d => d.Voucher).WithMany(p => p.VoucherLines)
                .HasForeignKey(d => d.VoucherId)
                .HasConstraintName("FK_VoucherLines_Voucher");
        });

        modelBuilder.Entity<PricingTemplate>(entity =>
        {
            entity.HasKey(e => e.PricingTemplateId);
            entity.ToTable("PricingTemplates");

            entity.Property(e => e.CostPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PricingTemplates_Products");

            entity.HasOne(d => d.Variant)
                .WithMany()
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PricingTemplates_Variants");
        });

        modelBuilder.Entity<CashierShift>(entity =>
        {
            entity.HasKey(e => e.ShiftId);
            entity.ToTable("CashierShifts");

            entity.Property(e => e.OpeningCash).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ClosingCash).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ExpectedCash).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Open");
            entity.Property(e => e.Remarks).HasMaxLength(500);

            entity.HasOne(d => d.Cashier)
                .WithMany()
                .HasForeignKey(d => d.CashierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CashierShifts_Users");

            entity.HasOne(d => d.Company)
                .WithMany()
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CashierShifts_Companies");

            entity.HasOne(d => d.Shop)
                .WithMany()
                .HasForeignKey(d => d.ShopId)
                .HasConstraintName("FK_CashierShifts_Shops");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
