using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysParam
{
    public int UniqueId { get; set; }

    public string? ItemName { get; set; }

    public string? ItemValue { get; set; }

    public string? Notes { get; set; }

    public int? Enabled { get; set; }

    public string? SystemType { get; set; }
}
