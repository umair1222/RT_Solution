using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class CustomerAddress
{
    public int AddressId { get; set; }

    public int CustomerId { get; set; }

    public string? AddressType { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public bool? IsDefault { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
