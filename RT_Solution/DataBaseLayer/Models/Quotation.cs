using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Quotation
{
    public int QuotationId { get; set; }

    public string QuotationNumber { get; set; } = null!;

    public int? CustomerId { get; set; }

    public int LocationId { get; set; }

    public DateTime QuotationDate { get; set; }

    public DateTime? ValidUntil { get; set; }

    public string Status { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public int CreatedBy { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Customer? Customer { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<QuotationDetail> QuotationDetails { get; set; } = new List<QuotationDetail>();

    public virtual Shop? Shop { get; set; }
}
