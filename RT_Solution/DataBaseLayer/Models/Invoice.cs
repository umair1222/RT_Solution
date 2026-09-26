using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int? OrderId { get; set; }

    public int? TransactionId { get; set; }

    public int? CustomerId { get; set; }

    public int LocationId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime? DueDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? BalanceDue { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Customer? Customer { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Shop? Shop { get; set; }

    public virtual Postransaction? Transaction { get; set; }
}
