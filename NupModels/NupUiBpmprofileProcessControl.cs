using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiBpmprofileProcessControl
{
    public string UniqueId { get; set; } = null!;

    public string? ProfileUniqueId { get; set; }

    public string? ProcessId { get; set; }

    public string? DiagramId { get; set; }

    public string? Data { get; set; }
}
