using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Return
{
    public int ReturnId { get; set; }

    public string ReturnNumber { get; set; } = null!;

    public int? OrderId { get; set; }

    public int? TransactionId { get; set; }

    public int LocationId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime ReturnDate { get; set; }

    public string ReturnStatus { get; set; } = null!;

    public string? ReturnReason { get; set; }

    public decimal? RefundAmount { get; set; }

    public string? RefundMethod { get; set; }

    public int ProcessedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? SaleId { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual User ProcessedByNavigation { get; set; } = null!;

    public virtual ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();

    public virtual Sale? Sale { get; set; }

    public virtual Shop? Shop { get; set; }

    public virtual Postransaction? Transaction { get; set; }
}
