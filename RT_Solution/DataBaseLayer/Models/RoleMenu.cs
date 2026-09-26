using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class RoleMenu
{
    public int RoleMenuId { get; set; }

    public int RoleId { get; set; }

    public int MenuId { get; set; }

    public bool? CanView { get; set; }

    public bool? CanAdd { get; set; }

    public bool? CanEdit { get; set; }

    public bool? CanDelete { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Menu Menu { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
