using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class PurchaseInvoiceDetail
{
    public int DetailId { get; set; }

    public int InvoiceId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual PurchaseInvoice Invoice { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
