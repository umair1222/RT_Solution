using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BackgroundJobLog
{
    public int LogId { get; set; }

    public int JobId { get; set; }

    public string JobName { get; set; } = null!;

    public DateTime ExecutedAt { get; set; }

    public int DurationMs { get; set; }

    public string Status { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public int RetryCount { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual BackgroundJob Job { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
