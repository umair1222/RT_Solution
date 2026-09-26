using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class ProductionEntry
{
    public int ProductionId { get; set; }

    public string ProductionNumber { get; set; } = null!;

    public int ProductId { get; set; }

    public int LocationId { get; set; }

    public decimal Quantity { get; set; }

    public int? BatchId { get; set; }

    public DateTime ProductionDate { get; set; }

    public string? Notes { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Location Location { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
