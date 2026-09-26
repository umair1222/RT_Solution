using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class ReturnDetail
{
    public int DetailId { get; set; }

    public int ReturnId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public decimal Quantity { get; set; }

    public decimal RefundPrice { get; set; }

    public string? Reason { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Return Return { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
