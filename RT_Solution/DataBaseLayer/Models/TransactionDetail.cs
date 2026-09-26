using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace DataBaseLayer.Models;

public partial class TransactionDetail
{
    public int DetailId { get; set; }

    public int TransactionId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? DiscountPercentage { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TaxPercentage { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Transaction Transaction { get; set; } = null!;

    public virtual ICollection<BatchAllocation> BatchAllocations { get; set; } = new List<BatchAllocation>();

    public int? CompanyId { get; set; }
    public int? ShopId { get; set; }

    [ForeignKey("CompanyId")]
    public virtual Company? Company { get; set; }

    [ForeignKey("ShopId")]
    public virtual Shop? Shop { get; set; }
}
