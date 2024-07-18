using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiDpsdataHistory
{
    public string? UniqueId { get; set; }

    public string? DpsuniqueId { get; set; }

    public string? DpsdiagramId { get; set; }

    public int? CompatibilityVersion { get; set; }

    public int? DeployVersion { get; set; }

    public int? SaveVersion { get; set; }

    public DateTime? CreateTime { get; set; }
}
