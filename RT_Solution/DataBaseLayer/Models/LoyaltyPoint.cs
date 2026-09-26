using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class LoyaltyPoint
{
    public int PointsId { get; set; }

    public int CustomerId { get; set; }

    public int? TransactionId { get; set; }

    public int? OrderId { get; set; }

    public decimal? PointsEarned { get; set; }

    public decimal? PointsRedeemed { get; set; }

    public string? TransactionType { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual Postransaction? Transaction { get; set; }
}
