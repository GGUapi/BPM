using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiFileList
{
    public string UniqueId { get; set; } = null!;

    public string? ParentUniqueId { get; set; }

    public string? DisplayName { get; set; }

    public int? Sort { get; set; }

    public string? Type { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastModifyTime { get; set; }
}
