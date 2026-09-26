using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class VoucherLine
{
    public int LineId { get; set; }

    public int VoucherId { get; set; }

    public int AccountId { get; set; }

    public string? Description { get; set; }

    public decimal Debit { get; set; }

    public decimal Credit { get; set; }

    public int SortOrder { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ChartOfAccount Account { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }

    public virtual Voucher Voucher { get; set; } = null!;
}
