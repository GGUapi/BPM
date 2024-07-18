using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysApilog
{
    public int UniqueId { get; set; }

    public DateTime? RequestTime { get; set; }

    public string? Requester { get; set; }

    public string? PostParams { get; set; }

    public string? Rvalue { get; set; }

    public int? Rstatus { get; set; }

    public string? Provider { get; set; }

    public string? FromPage { get; set; }

    public string? ClientIp { get; set; }
}
