using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class GeneralLedger
{
    public int LedgerId { get; set; }

    public int AccountId { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? TransactionType { get; set; }

    public string? ReferenceNumber { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public string? Description { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ChartOfAccount Account { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
