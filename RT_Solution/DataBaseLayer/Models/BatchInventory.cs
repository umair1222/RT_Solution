using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BatchInventory
{
    public int BatchInventoryId { get; set; }

    public int BatchId { get; set; }

    public int LocationId { get; set; }

    public decimal AvailableQuantity { get; set; }

    public decimal ReservedQuantity { get; set; }

    public decimal DamagedQuantity { get; set; }

    public DateTime? LastStockCheck { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch Batch { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
