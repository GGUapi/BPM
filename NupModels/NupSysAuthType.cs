using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysAuthType
{
    public int UniqueId { get; set; }

    public string? AuthName { get; set; }

    public string? AuthId { get; set; }

    public string? CookieValue { get; set; }
}
