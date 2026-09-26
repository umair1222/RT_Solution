using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class CashierShift
{
    public int ShiftId { get; set; }

    public int CashierId { get; set; }

    public DateTime OpenTime { get; set; }

    public DateTime? CloseTime { get; set; }

    public decimal OpeningCash { get; set; }

    public decimal? ClosingCash { get; set; }

    public decimal? ExpectedCash { get; set; }

    public string Status { get; set; } = "Open";

    public string? Remarks { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }

    public virtual User Cashier { get; set; } = null!;
}
