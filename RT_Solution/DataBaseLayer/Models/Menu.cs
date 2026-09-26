using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Menu
{
    public int MenuId { get; set; }

    public string MenuName { get; set; } = null!;

    public string? ActionName { get; set; }

    public string? ControllerName { get; set; }

    public string? Icon { get; set; }

    public int? ParentMenuId { get; set; }

    public bool? IsActive { get; set; }

    public int? DisplayOrder { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<Menu> InverseParentMenu { get; set; } = new List<Menu>();

    public virtual Menu? ParentMenu { get; set; }

    public virtual ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();

    public virtual Shop? Shop { get; set; }
}
