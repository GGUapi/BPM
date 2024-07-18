using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiDeployList
{
    public string UniqueId { get; set; } = null!;

    public string? ItemUniqueId { get; set; }

    public int? Version { get; set; }

    public string? Type { get; set; }
}
