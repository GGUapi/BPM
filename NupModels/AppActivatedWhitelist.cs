using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class AppActivatedWhitelist
{
    public string AccountId { get; set; } = null!;

    public string? UserName { get; set; }

    public DateTime? UpdatedateLog { get; set; }

    public string? UpdaterLog { get; set; }
}
