using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class ProductVariant
{
    public int VariantId { get; set; }

    public int ProductId { get; set; }

    public string? VariantName { get; set; }

    public string VariantSku { get; set; } = null!;

    public string? VariantBarcode { get; set; }

    public string? Size { get; set; }

    public string? Color { get; set; }

    public decimal? Weight { get; set; }

    public decimal? VariantCostPrice { get; set; }

    public decimal? VariantSellingPrice { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CustomAttributes { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
