using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysWebSocketUser
{
    public int AutoCounter { get; set; }

    public string? System { get; set; }

    public string? AccountId { get; set; }

    public string? CreateUserId { get; set; }

    public DateTime? CreateDt { get; set; }
}
