using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysFileWhiteList
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? Type { get; set; }

    public string? FileExtension { get; set; }

    public int? FileSize { get; set; }

    public string? Notify { get; set; }

    public string? Modifier { get; set; }

    public DateTime? ModifyTime { get; set; }

    public int? DelTag { get; set; }
}
