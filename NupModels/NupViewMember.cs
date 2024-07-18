using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupViewMember
{
    public string AccountId { get; set; } = null!;

    public string? MemberName { get; set; }

    public string? Email { get; set; }

    public string? Photograph { get; set; }

    public string DeptId { get; set; } = null!;

    public string? DeptName { get; set; }

    public string? ParentDept { get; set; }

    public byte? IsMainJob { get; set; }

    public string? DefaultLang { get; set; }

    public byte? Enabled { get; set; }

    public string? Password { get; set; }

    public string CompanyId { get; set; } = null!;

    public string? ViewCompanyId { get; set; }

    public byte? KickPriority { get; set; }

    public int? LockFlag { get; set; }

    public DateTime? LockDate { get; set; }
}
