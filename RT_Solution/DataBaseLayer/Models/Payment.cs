using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public string PaymentNumber { get; set; } = null!;

    public int? InvoiceId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PaymentDate { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public int RecordedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Invoice? Invoice { get; set; }

    public virtual User RecordedByNavigation { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
