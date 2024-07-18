using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgDeptGradeInfo
{
    public long AutoCounter { get; set; }

    public string? GradeId { get; set; }

    public string? DisplayName { get; set; }

    public short? GradeNum { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
