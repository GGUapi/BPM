using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLog
{
    public int UniqueId { get; set; }

    public string? FromWhere { get; set; }

    public DateTime? RequestTime { get; set; }

    public string? Requester { get; set; }

    public string? Action { get; set; }

    public string? SerialId { get; set; }

    public int? Status { get; set; }

    public string? Message { get; set; }

    public string? ClientIp { get; set; }
}
