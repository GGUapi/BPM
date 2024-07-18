using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiLog
{
    public long AutoCounter { get; set; }

    public string AccountId { get; set; } = null!;

    public string? Action { get; set; }

    public string? Content { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? ClientIp { get; set; }
}
