using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiUitemplateDatum
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? ImgUrl { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? Tags { get; set; }
}
