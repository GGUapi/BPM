using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiDpsregistry
{
    public string UniqueId { get; set; } = null!;

    public string? ServerHost { get; set; }

    public string? WhiteList { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastModifyTime { get; set; }
}
