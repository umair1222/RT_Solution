using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BatchTransferLog
{
    public int TransferId { get; set; }

    public int BatchId { get; set; }

    public int FromLocationId { get; set; }

    public int ToLocationId { get; set; }

    public int QuantityTransferred { get; set; }

    public string? TransferReason { get; set; }

    public DateTime TransferDate { get; set; }

    public int TransferredBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch Batch { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Location FromLocation { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual Location ToLocation { get; set; } = null!;

    public virtual User TransferredByNavigation { get; set; } = null!;
}
