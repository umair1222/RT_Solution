using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public string TransactionNumber { get; set; } = null!; // Customer Invoice No

    public int TransactionTypeId { get; set; } // 1 = Sale, 2 = Return

    public int? CustomerId { get; set; }

    public DateTime TransactionDate { get; set; }

    public DateTime? DueDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal? AmountPaid { get; set; }

    public decimal? BalanceDue { get; set; }

    public string Status { get; set; } = null!;

    public string PaymentStatus { get; set; } = null!;

    public int CreatedBy { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<TransactionDetail> TransactionDetails { get; set; } = new List<TransactionDetail>();

    public int? CompanyId { get; set; }
    public int? ShopId { get; set; }

    [ForeignKey("CompanyId")]
    public virtual Company? Company { get; set; }

    [ForeignKey("ShopId")]
    public virtual Shop? Shop { get; set; }
}
