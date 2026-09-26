using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class GoodsReceiptNote
{
    public int GrnId { get; set; }

    public string GrnNumber { get; set; } = null!;

    public int PurchaseOrderId { get; set; }

    public int LocationId { get; set; }

    public DateTime ReceiptDate { get; set; }

    public int ReceivedBy { get; set; }

    public string Status { get; set; } = null!;

    public int? VerifiedBy { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<GrnDetail> GrnDetails { get; set; } = new List<GrnDetail>();

    public virtual Location Location { get; set; } = null!;

    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    public virtual User ReceivedByNavigation { get; set; } = null!;

    public virtual Shop? Shop { get; set; }

    public virtual User? VerifiedByNavigation { get; set; }
}
