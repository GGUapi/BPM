using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysStrConv
{
    public int UniqueId { get; set; }

    public string? Str { get; set; }

    public string? ReplaceStr { get; set; }

    public string? Lang { get; set; }
}
