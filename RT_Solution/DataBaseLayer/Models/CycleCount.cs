using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class CycleCount
{
    public int CycleCountId { get; set; }

    public int LocationId { get; set; }

    public string CycleCountNumber { get; set; } = null!;

    public DateTime CountDate { get; set; }

    public int StartedBy { get; set; }

    public int? CompletedBy { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CountedAt { get; set; }

    public DateTime? ReconciliedAt { get; set; }

    public string? Notes { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User? CompletedByNavigation { get; set; }

    public virtual ICollection<CycleCountDetail> CycleCountDetails { get; set; } = new List<CycleCountDetail>();

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual User StartedByNavigation { get; set; } = null!;
}
