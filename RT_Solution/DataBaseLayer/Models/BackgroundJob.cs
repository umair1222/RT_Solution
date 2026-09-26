using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BackgroundJob
{
    public int JobId { get; set; }

    public string JobName { get; set; } = null!;

    public string? Description { get; set; }

    public string CronExpression { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime? LastRun { get; set; }

    public DateTime? NextRun { get; set; }

    public int Progress { get; set; }

    public string? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public int SortOrder { get; set; }

    public virtual ICollection<BackgroundJobLog> BackgroundJobLogs { get; set; } = new List<BackgroundJobLog>();

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }
}
