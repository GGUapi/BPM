using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLoginAlert
{
    public int AutoCounter { get; set; }

    public string? AlertBody { get; set; }

    public string? AlertUrl { get; set; }

    public string? Lang { get; set; }

    public string? DefaultFlag { get; set; }
}
