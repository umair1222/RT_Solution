using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    public int LocationId { get; set; }

    public decimal TotalQuantity { get; set; }

    public decimal AvailableQuantity { get; set; }

    public decimal ReservedQuantity { get; set; }

    public decimal DamagedQuantity { get; set; }

    public DateTime? LastStockCheck { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? BinLocation { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
