using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string Status { get; set; } = null!;

    public decimal? WorkingHours { get; set; }

    public int? LocationId { get; set; }

    public string? Notes { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Location? Location { get; set; }

    public virtual Shop? Shop { get; set; }
}
