using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class StockTransferDetail
{
    public int DetailId { get; set; }

    public int TransferId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int QuantitySent { get; set; }

    public int? QuantityReceived { get; set; }

    public decimal? UnitCost { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual StockTransfer Transfer { get; set; } = null!;
}
