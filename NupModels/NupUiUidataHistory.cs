using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiUidataHistory
{
    public string UniqueId { get; set; } = null!;

    public string? UiuniqueId { get; set; }

    public int? CompatibilityVersion { get; set; }

    public int? DeployVersion { get; set; }

    public int? SaveVersion { get; set; }

    public DateTime? CreateTime { get; set; }
}
