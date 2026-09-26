using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class PricingTemplate
{
    public int PricingTemplateId { get; set; }

    public int ProductId { get; set; }

    public int? VariantId { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual ProductVariant? Variant { get; set; }
}
