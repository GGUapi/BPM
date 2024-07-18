using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgMemberStruct
{
    public long AutoCounter { get; set; }

    public string? AccountId { get; set; }

    public string? DeptId { get; set; }

    public string? TitleId { get; set; }

    public int? JobGrade { get; set; }

    public byte? IsMainJob { get; set; }

    public byte? ApproveRight { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public byte? Enabled { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? Instructor { get; set; }

    public string? PersonalAide { get; set; }

    public string? WorkCalendarId { get; set; }

    public string? MemberKey { get; set; }
}
