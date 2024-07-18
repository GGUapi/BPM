using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiTagsDetail
{
    public string UniqueId { get; set; } = null!;

    public string? Tag { get; set; }

    public string? Value { get; set; }
}
