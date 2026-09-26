using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class AccountSetup
{
    public int SetupId { get; set; }

    public string AccountKey { get; set; } = null!;

    public int AccountId { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ChartOfAccount Account { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Shop? Shop { get; set; }
}
