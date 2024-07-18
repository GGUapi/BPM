using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiDpsdatum
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? Author { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastModifyTime { get; set; }

    public string? Tags { get; set; }
}
