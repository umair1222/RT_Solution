using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class PurchaseOrder
{
    public int PurchaseOrderId { get; set; }

    public string Ponumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public int LocationId { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime? ExpectedDelivery { get; set; }

    public DateTime? ActualDelivery { get; set; }

    public string Postatus { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? FreightCost { get; set; }

    public int CreatedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public decimal TaxPercentage { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal DiscountPercentage { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<GoodsReceiptNote> GoodsReceiptNotes { get; set; } = new List<GoodsReceiptNote>();

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual Shop? Shop { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
