using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BillOfMaterial
{
    public int Bomid { get; set; }

    public int ParentProductId { get; set; }

    public int ComponentProductId { get; set; }

    public decimal Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product ComponentProduct { get; set; } = null!;

    public virtual Product ParentProduct { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
