using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysWebSocketConnection
{
    public string ConnectionId { get; set; } = null!;

    public string? AccountId { get; set; }

    public string? LoginId { get; set; }

    public int? Status { get; set; }

    public DateTime? UpdatedTime { get; set; }
}
