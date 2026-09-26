using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class StockAdjustment
{
    public int AdjustmentId { get; set; }

    public string AdjustmentNumber { get; set; } = null!;

    public int LocationId { get; set; }

    public DateTime AdjustmentDate { get; set; }

    public string? Reason { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; set; } = new List<StockAdjustmentDetail>();
}
