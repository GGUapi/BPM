using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysGpssetting
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public int? Enabled { get; set; }

    public string? LatAndLng { get; set; }

    public int? Radius { get; set; }
}
