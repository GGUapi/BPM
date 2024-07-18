using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiTag
{
    public string? UniqueId { get; set; }

    public string Tag { get; set; } = null!;

    public string? Type { get; set; }
}
