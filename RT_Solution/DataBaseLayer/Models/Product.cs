using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public string? Barcode { get; set; }

    public int CategoryId { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public string? UnitOfMeasure { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal? MinMargin { get; set; }

    public decimal? MaxDiscount { get; set; }

    public int ReorderLevel { get; set; }

    public int? ReorderQuantity { get; set; }

    public bool TrackBatches { get; set; }

    public bool IsPerishable { get; set; }

    public int? ShelfLife { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? CustomAttributes { get; set; }

    public decimal Multiplier { get; set; }

    public int? BatchSize { get; set; }

    public string ProductType { get; set; } = null!;

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<BillOfMaterial> BillOfMaterialComponentProducts { get; set; } = new List<BillOfMaterial>();

    public virtual ICollection<BillOfMaterial> BillOfMaterialParentProducts { get; set; } = new List<BillOfMaterial>();

    public virtual Category Category { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual ICollection<CycleCountDetail> CycleCountDetails { get; set; } = new List<CycleCountDetail>();

    public virtual ICollection<GrnDetail> GrnDetails { get; set; } = new List<GrnDetail>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<PostransactionDetail> PostransactionDetails { get; set; } = new List<PostransactionDetail>();

    public virtual ICollection<ProductBatch> ProductBatches { get; set; } = new List<ProductBatch>();

    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    public virtual ICollection<ProductionEntry> ProductionEntries { get; set; } = new List<ProductionEntry>();

    public virtual ICollection<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; set; } = new List<PurchaseInvoiceDetail>();

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual ICollection<QuotationDetail> QuotationDetails { get; set; } = new List<QuotationDetail>();

    public virtual ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();

    public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; set; } = new List<StockAdjustmentDetail>();

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; set; } = new List<StockTransferDetail>();

    public virtual ICollection<UnitOfMeasureConversion> UnitOfMeasureConversions { get; set; } = new List<UnitOfMeasureConversion>();
}
