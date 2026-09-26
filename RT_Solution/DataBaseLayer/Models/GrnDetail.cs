using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class GrnDetail
{
    public int DetailId { get; set; }

    public int GrnId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public decimal? OrderedQuantity { get; set; }

    public decimal ReceivedQuantity { get; set; }

    public decimal? RejectedQuantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public string? RejectionReason { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual GoodsReceiptNote Grn { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
