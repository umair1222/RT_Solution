using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class PurchaseInvoice
{
    public int InvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int PurchaseOrderId { get; set; }

    public int SupplierId { get; set; }

    public int LocationId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime? DueDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal? PaidAmount { get; set; }

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; set; } = new List<PurchaseInvoiceDetail>();

    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
