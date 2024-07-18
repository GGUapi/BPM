using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLviewItemModel
{
    public int UniqueId { get; set; }

    public string? ModelId { get; set; }

    public string? ModelName { get; set; }

    public string? Icon { get; set; }

    public int? ColXs { get; set; }

    public int? ColSm { get; set; }

    public int? ColMd { get; set; }

    public int? ColLg { get; set; }

    public int? RowHeight { get; set; }

    public string? Language { get; set; }

    public int? SortNo { get; set; }

    public int? Enabled { get; set; }

    public string? Url { get; set; }

    public int? Private { get; set; }
}
