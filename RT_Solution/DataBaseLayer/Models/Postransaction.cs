using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Postransaction
{
    public int TransactionId { get; set; }

    public string TransactionNumber { get; set; } = null!;

    public int LocationId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal SubTotal { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal FinalAmount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public int CashierId { get; set; }

    public string? TerminalId { get; set; }

    public string? ReceiptNumber { get; set; }

    public string? Notes { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual User Cashier { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<LoyaltyPoint> LoyaltyPoints { get; set; } = new List<LoyaltyPoint>();

    public virtual ICollection<PostransactionDetail> PostransactionDetails { get; set; } = new List<PostransactionDetail>();

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual Shop? Shop { get; set; }
}
