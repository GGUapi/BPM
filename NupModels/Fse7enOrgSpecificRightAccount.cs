using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgSpecificRightAccount
{
    public long AutoCounter { get; set; }

    public string? RightId { get; set; }

    public string? AccountId { get; set; }

    public string? DeptId { get; set; }

    public byte? ApproveRight { get; set; }

    public short? IfChangeGrade { get; set; }

    public int? NewJobGrade { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
