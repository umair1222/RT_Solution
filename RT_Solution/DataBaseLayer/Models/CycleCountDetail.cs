using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class CycleCountDetail
{
    public int DetailId { get; set; }

    public int CycleCountId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int? SystemQuantity { get; set; }

    public int? CountedQuantity { get; set; }

    public int? Variance { get; set; }

    public string? Notes { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual CycleCount CycleCount { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
