using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class StockTransfer
{
    public int TransferId { get; set; }

    public string TransferNumber { get; set; } = null!;

    public int FromLocationId { get; set; }

    public int ToLocationId { get; set; }

    public DateTime TransferDate { get; set; }

    public DateTime? ExpectedDelivery { get; set; }

    public DateTime? ActualDelivery { get; set; }

    public string Status { get; set; } = null!;

    public int InitiatedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public int? ReceivedBy { get; set; }

    public decimal? TotalCost { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Location FromLocation { get; set; } = null!;

    public virtual User InitiatedByNavigation { get; set; } = null!;

    public virtual User? ReceivedByNavigation { get; set; }

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; set; } = new List<StockTransferDetail>();

    public virtual Location ToLocation { get; set; } = null!;
}
