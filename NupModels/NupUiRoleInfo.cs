using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiRoleInfo
{
    public string UniqueId { get; set; } = null!;

    public DateTime? CreateTime { get; set; }

    public DateTime? LastModifyTime { get; set; }
}
