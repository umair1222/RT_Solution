using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class PostransactionDetail
{
    public int DetailId { get; set; }

    public int TransactionId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? Discount { get; set; }

    public decimal LineTotal { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ProductBatch? Batch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual Postransaction Transaction { get; set; } = null!;
}
