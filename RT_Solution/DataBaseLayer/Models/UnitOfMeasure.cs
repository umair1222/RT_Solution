using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class UnitOfMeasure
{
    public int UomId { get; set; }

    public string UomCode { get; set; } = null!;

    public string UomName { get; set; } = null!;

    public bool IsActive { get; set; }

    public decimal Multiplier { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }
}
