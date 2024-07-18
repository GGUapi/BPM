using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupAppPrintscreenLog
{
    public int UniqueId { get; set; }

    public string? AccountId { get; set; }

    public string? DisplayName { get; set; }

    public string? Url { get; set; }

    public DateTime? EventDate { get; set; }
}
