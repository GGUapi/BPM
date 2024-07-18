using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiLangDataList
{
    public string UniqueId { get; set; } = null!;

    public string? FileId { get; set; }

    public string? DisplayName { get; set; }

    public string? Data { get; set; }

    public byte? Status { get; set; }

    public DateTime? CreateTime { get; set; }
}
