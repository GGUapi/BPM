using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiRenderDataLog
{
    public string UniqueId { get; set; } = null!;

    public string? RequisitionId { get; set; }

    public string? BeforeRenderData { get; set; }

    public string? RenderDataDiff { get; set; }

    public string? AfterRenderData { get; set; }

    public string? Editor { get; set; }

    public DateTime? CreateTime { get; set; }
}
