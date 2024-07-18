using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgSpecificRightInfo
{
    public long AutoCounter { get; set; }

    public string? RightId { get; set; }

    public string? DisplayName { get; set; }

    public string? Inheritance { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public short? RangeLower { get; set; }

    public short? RangeUpper { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
