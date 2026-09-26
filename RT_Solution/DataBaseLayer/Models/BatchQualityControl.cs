using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BatchQualityControl
{
    public int Qcid { get; set; }

    public int BatchId { get; set; }

    public int LocationId { get; set; }

    public DateTime InspectionDate { get; set; }

    public int QuantityInspected { get; set; }

    public int QuantityAccepted { get; set; }

    public int QuantityRejected { get; set; }

    public string? RejectionReason { get; set; }

    public int InspectedBy { get; set; }

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch Batch { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual User InspectedByNavigation { get; set; } = null!;

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
