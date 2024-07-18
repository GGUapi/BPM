using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSsolog
{
    public int UniqueId { get; set; }

    public DateTime? RequestTime { get; set; }

    public string? Requester { get; set; }

    public string? Url { get; set; }

    public string? TargetPage { get; set; }

    public int? Status { get; set; }

    public string? System { get; set; }

    public string? FromPage { get; set; }

    public string? ClientIp { get; set; }
}
