using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class UnitOfMeasureConversion
{
    public int ConversionId { get; set; }

    public int ProductId { get; set; }

    public string FromUom { get; set; } = null!;

    public string ToUom { get; set; } = null!;

    public decimal ConversionFactor { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
