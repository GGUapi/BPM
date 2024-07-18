using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysWebStyle
{
    public int UniqueId { get; set; }

    public string? WebStyle { get; set; }

    public int? LeftMenu { get; set; }

    public int? FixedMenuBar { get; set; }

    public int? Enabled { get; set; }
}
