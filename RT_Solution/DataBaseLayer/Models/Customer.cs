using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string CustomerCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string CustomerType { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? AlternatePhone { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public string? TaxId { get; set; }

    public decimal? CreditLimit { get; set; }

    public decimal LoyaltyPoints { get; set; }

    public string LoyaltyTier { get; set; } = null!;

    public decimal TotalPurchases { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? PreferredLanguage { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public int? CustomerGroupId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; } = new List<CustomerAddress>();

    public virtual CustomerGroup? CustomerGroup { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<LoyaltyPoint> LoyaltyPointsNavigation { get; set; } = new List<LoyaltyPoint>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Postransaction> Postransactions { get; set; } = new List<Postransaction>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual Shop? Shop { get; set; }
}
