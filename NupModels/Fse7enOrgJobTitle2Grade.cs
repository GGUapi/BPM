using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgJobTitle2Grade
{
    public long AutoCounter { get; set; }

    public string? TitleId { get; set; }

    public string? DisplayName { get; set; }

    public int? JobGrade { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? CompanyId { get; set; }
}
