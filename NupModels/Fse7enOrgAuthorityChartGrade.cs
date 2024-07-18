using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgAuthorityChartGrade
{
    public long AutoCounter { get; set; }

    public string? AuthChartId { get; set; }

    public int? GradeNum { get; set; }

    public decimal? Amount { get; set; }

    public string? AtomId { get; set; }

    public short? AtomType { get; set; }

    public short? Version { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
