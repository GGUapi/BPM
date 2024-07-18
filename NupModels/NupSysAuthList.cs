using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysAuthList
{
    public int UniqueId { get; set; }

    public string? AuthId { get; set; }

    public string? AccountId { get; set; }

    public string? CookieValue { get; set; }
}
