using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class LoyaltyProgram
{
    public int ProgramId { get; set; }

    public string ProgramName { get; set; } = null!;

    public string Tier { get; set; } = null!;

    public int? MinPoints { get; set; }

    public int? MaxPoints { get; set; }

    public decimal? PointsPerRupee { get; set; }

    public decimal? RewardValue { get; set; }

    public string? Benefits { get; set; }

    public bool IsActive { get; set; }

    public int? LoyaltyTypeId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public int? CustomerGroupId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual CustomerGroup? CustomerGroup { get; set; }

    public virtual LoyaltyType? LoyaltyType { get; set; }

    public virtual Shop? Shop { get; set; }
}
