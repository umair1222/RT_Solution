using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class EmployeeShift
{
    public int ShiftId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly ShiftDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int LocationId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Location Location { get; set; } = null!;

    public virtual Shop? Shop { get; set; }
}
