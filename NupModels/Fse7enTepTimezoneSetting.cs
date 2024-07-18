using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepTimezoneSetting
{
    public int UniqueId { get; set; }

    public string? TimezoneName { get; set; }

    public string? TimezonePst { get; set; }

    public string? TimezoneSvr { get; set; }

    public byte? EnableFlag { get; set; }

    public byte? DefaultFlag { get; set; }
}
