using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class ProductBatch
{
    public int BatchId { get; set; }

    public int ProductId { get; set; }

    public string BatchNumber { get; set; } = null!;

    public string? SerialNumber { get; set; }

    public DateTime? ManufacturingDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public DateTime ReceivingDate { get; set; }

    public string? SupplierLotNumber { get; set; }

    public decimal CostPriceAtBatch { get; set; }

    public decimal TotalQuantityReceived { get; set; }

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<BatchAllocation> BatchAllocations { get; set; } = new List<BatchAllocation>();

    public virtual ICollection<BatchExpiryAlert> BatchExpiryAlerts { get; set; } = new List<BatchExpiryAlert>();

    public virtual ICollection<BatchInventory> BatchInventories { get; set; } = new List<BatchInventory>();

    public virtual ICollection<BatchQualityControl> BatchQualityControls { get; set; } = new List<BatchQualityControl>();

    public virtual ICollection<BatchTransferLog> BatchTransferLogs { get; set; } = new List<BatchTransferLog>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<CycleCountDetail> CycleCountDetails { get; set; } = new List<CycleCountDetail>();

    public virtual ICollection<GrnDetail> GrnDetails { get; set; } = new List<GrnDetail>();

    public virtual ICollection<PostransactionDetail> PostransactionDetails { get; set; } = new List<PostransactionDetail>();

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<ProductionEntry> ProductionEntries { get; set; } = new List<ProductionEntry>();

    public virtual ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; set; } = new List<StockAdjustmentDetail>();

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; set; } = new List<StockTransferDetail>();
}
