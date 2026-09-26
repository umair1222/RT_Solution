using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Promotion
{
    public int PromotionId { get; set; }

    public string PromotionCode { get; set; } = null!;

    public string PromotionName { get; set; } = null!;

    public string? Description { get; set; }

    public string DiscountType { get; set; } = null!;

    public decimal DiscountValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal? MinimumPurchase { get; set; }

    public decimal? MaxDiscount { get; set; }

    public int? MaxUses { get; set; }

    public int? CurrentUses { get; set; }

    public string? ApplicableLocations { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }
}
