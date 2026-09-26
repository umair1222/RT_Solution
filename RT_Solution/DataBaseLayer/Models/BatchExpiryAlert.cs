using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BatchExpiryAlert
{
    public int AlertId { get; set; }

    public int BatchId { get; set; }

    public int LocationId { get; set; }

    public string AlertType { get; set; } = null!;

    public int CurrentQuantity { get; set; }

    public DateTime AlertDate { get; set; }

    public bool IsResolved { get; set; }

    public string? ResolvedAction { get; set; }

    public DateTime? ResolvedDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch Batch { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
