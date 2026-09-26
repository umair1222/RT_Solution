using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class QuotationDetail
{
    public int DetailId { get; set; }

    public int QuotationId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? Discount { get; set; }

    public decimal LineTotal { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Quotation Quotation { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
