using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLogLogin
{
    public int UniqueId { get; set; }

    public string? Type { get; set; }

    public string? AccountId { get; set; }

    public string? Status { get; set; }

    public string? SystemMsg { get; set; }

    public string? Ip { get; set; }

    public DateTime? EventDate { get; set; }

    public int? IsMobile { get; set; }
}
