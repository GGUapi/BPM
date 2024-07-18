using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class F7organViewCurrMember
{
    public string? DeptName { get; set; }

    public string? MemberName { get; set; }

    public string? TitleCaption { get; set; }

    public int? JobGrade { get; set; }

    public string? DeptId { get; set; }

    public string? TitleId { get; set; }

    public string? AccountId { get; set; }

    public byte? IsMainJob { get; set; }

    public byte? ApproveRight { get; set; }

    public string? Agent1st { get; set; }

    public string? Agent2nd { get; set; }

    public short? SortOrder { get; set; }

    public string? ViewCompanyId { get; set; }

    public string? CompanyId { get; set; }
}
