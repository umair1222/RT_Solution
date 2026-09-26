using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class StockAdjustmentDetail
{
    public int DetailId { get; set; }

    public int AdjustmentId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public decimal AdjustedQuantity { get; set; }

    public string? Reason { get; set; }

    public decimal? PreviousQuantity { get; set; }

    public decimal? NewQuantity { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual StockAdjustment Adjustment { get; set; } = null!;

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
