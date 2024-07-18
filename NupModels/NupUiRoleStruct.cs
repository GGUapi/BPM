using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiRoleStruct
{
    public string UniqueId { get; set; } = null!;

    public int? Value { get; set; }

    public string RoleId { get; set; } = null!;
}
