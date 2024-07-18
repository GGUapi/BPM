using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiRenderDatum
{
    public string RequisitionId { get; set; } = null!;

    public string UniqueId { get; set; } = null!;

    public string? RenderData { get; set; }

    public string? BpmprofileUniqueId { get; set; }
}
