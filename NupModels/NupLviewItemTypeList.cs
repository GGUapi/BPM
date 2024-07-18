using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLviewItemTypeList
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public string? Enabled { get; set; }

    public int? SortNo { get; set; }

    public string? Language { get; set; }

    public string? ItemType { get; set; }

    public int? Private { get; set; }
}
