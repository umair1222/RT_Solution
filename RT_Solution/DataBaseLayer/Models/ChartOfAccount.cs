using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class ChartOfAccount
{
    public int AccountId { get; set; }

    public string AccountCode { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public string AccountType { get; set; } = null!;

    public string? ParentAccountNo { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? CurrentBalance { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int SortOrder { get; set; }

    public int IsSystemgenerated { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<AccountSetup> AccountSetups { get; set; } = new List<AccountSetup>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<GeneralLedger> GeneralLedgers { get; set; } = new List<GeneralLedger>();

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();

    public virtual ICollection<VoucherLine> VoucherLines { get; set; } = new List<VoucherLine>();
}
