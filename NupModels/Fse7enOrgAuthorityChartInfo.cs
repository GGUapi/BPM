using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgAuthorityChartInfo
{
    public long AutoCounter { get; set; }

    public string? AuthChartId { get; set; }

    public string? DisplayName { get; set; }

    public short? GradeType { get; set; }

    public short? SortOrder { get; set; }

    public short? Version { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
