using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgFormDelegateInfo
{
    public long AutoCounter { get; set; }

    public string? DelegateId { get; set; }

    public string? DiagramIdentify { get; set; }

    public string? AccountId { get; set; }

    public string? DeptId { get; set; }

    public byte? DelegateType { get; set; }

    public byte? AbsentHandling { get; set; }

    public short? SortOrder { get; set; }

    public short? Version { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
