using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class TblAccountLedger
{
    public int LedgerId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public decimal Debit { get; set; }

    public decimal Credit { get; set; }

    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }
    public int? ShopId { get; set; }

    [ForeignKey("CompanyId")]
    public virtual Company? Company { get; set; }

    [ForeignKey("ShopId")]
    public virtual Shop? Shop { get; set; }
}
