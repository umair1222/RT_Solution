using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class EmployeeFingerprint
{
    public int FingerprintId { get; set; }

    public int EmployeeId { get; set; }

    public int FingerIndex { get; set; }

    public string TemplateData { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
