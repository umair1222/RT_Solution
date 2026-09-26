using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class BatchAllocation
{
    public int AllocationId { get; set; }

    public int SaleDetailId { get; set; }

    public int BatchId { get; set; }

    public decimal AllocatedQuantity { get; set; }

    public decimal FulfilledQuantity { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch Batch { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }
}
