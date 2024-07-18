using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiVersion
{
    public int Version { get; set; }

    public byte? Status { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastRunningTime { get; set; }
}
