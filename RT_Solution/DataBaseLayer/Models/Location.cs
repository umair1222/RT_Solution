using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Location
{
    public int LocationId { get; set; }

    public string LocationCode { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public string LocationType { get; set; } = null!;

    public int? ParentLocationId { get; set; }

    public string Address { get; set; } = null!;

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public int? ManagerId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<BatchExpiryAlert> BatchExpiryAlerts { get; set; } = new List<BatchExpiryAlert>();

    public virtual ICollection<BatchInventory> BatchInventories { get; set; } = new List<BatchInventory>();

    public virtual ICollection<BatchQualityControl> BatchQualityControls { get; set; } = new List<BatchQualityControl>();

    public virtual ICollection<BatchTransferLog> BatchTransferLogFromLocations { get; set; } = new List<BatchTransferLog>();

    public virtual ICollection<BatchTransferLog> BatchTransferLogToLocations { get; set; } = new List<BatchTransferLog>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<CycleCount> CycleCounts { get; set; } = new List<CycleCount>();

    public virtual ICollection<EmployeeShift> EmployeeShifts { get; set; } = new List<EmployeeShift>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<GoodsReceiptNote> GoodsReceiptNotes { get; set; } = new List<GoodsReceiptNote>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Location> InverseParentLocation { get; set; } = new List<Location>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual User? Manager { get; set; }

    public virtual Location? ParentLocation { get; set; }

    public virtual ICollection<Postransaction> Postransactions { get; set; } = new List<Postransaction>();

    public virtual ICollection<ProductionEntry> ProductionEntries { get; set; } = new List<ProductionEntry>();

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockAdjustment> StockAdjustments { get; set; } = new List<StockAdjustment>();

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<StockTransfer> StockTransferFromLocations { get; set; } = new List<StockTransfer>();

    public virtual ICollection<StockTransfer> StockTransferToLocations { get; set; } = new List<StockTransfer>();
}
