using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public int? UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public DateOnly JoiningDate { get; set; }

    public string Department { get; set; } = null!;

    public string? Designation { get; set; }

    public int? ReportingTo { get; set; }

    public int? LocationId { get; set; }

    public decimal? BasicSalary { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<EmployeeShift> EmployeeShifts { get; set; } = new List<EmployeeShift>();

    public virtual ICollection<Employee> InverseReportingToNavigation { get; set; } = new List<Employee>();

    public virtual Location? Location { get; set; }

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

    public virtual Employee? ReportingToNavigation { get; set; }

    public virtual Shop? Shop { get; set; }

    public virtual User? User { get; set; }

    public virtual ICollection<EmployeeFingerprint> EmployeeFingerprints { get; set; } = new List<EmployeeFingerprint>();
}
