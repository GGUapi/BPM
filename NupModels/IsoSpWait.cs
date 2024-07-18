using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class IsoSpWait
{
    public int UniqueId { get; set; }

    public string? SpContent { get; set; }

    public DateTime? SubmitDateTime { get; set; }

    public int? Status { get; set; }

    public DateTime? MakeDateTime { get; set; }
}
