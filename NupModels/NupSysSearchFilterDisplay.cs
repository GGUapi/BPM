using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSearchFilterDisplay
{
    public int AutoCounter { get; set; }

    public string SearchUniqueId { get; set; } = null!;

    public string FilterField { get; set; } = null!;

    public string FieldValue { get; set; } = null!;

    public string FieldDisplay { get; set; } = null!;

    public string? Lang { get; set; }
}
