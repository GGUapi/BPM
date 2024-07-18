using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiUiimportDpsdatum
{
    public string UniqueId { get; set; } = null!;

    public string? DpsuniqueId { get; set; }

    public string? ImportKey { get; set; }

    public string? DisplayName { get; set; }

    public string? DpsdiagramId { get; set; }

    public string? Data { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? Tags { get; set; }
}
