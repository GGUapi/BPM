using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysWebSocketList
{
    public string LoginId { get; set; } = null!;

    public string System { get; set; } = null!;

    public int IsMobile { get; set; }

    public string? AccountId { get; set; }

    public int? Status { get; set; }

    public int? WindowsLogin { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public DateTime? CreatedTime { get; set; }
}
