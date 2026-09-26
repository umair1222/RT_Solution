using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierCode { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public string? PaymentTerms { get; set; }

    public string? TaxId { get; set; }

    public decimal? Rating { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Website { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal? CreditLimit { get; set; }

    public int? AccountId { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ChartOfAccount? Account { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual Shop? Shop { get; set; }
}
