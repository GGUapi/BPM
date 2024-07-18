using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class F7organLviewRoleInfo
{
    public int AutoCounter { get; set; }

    public string? RoleId { get; set; }

    public string? DisplayName { get; set; }

    public short? Version { get; set; }

    public string? WhoChangedName { get; set; }

    public DateTime? WhenChanged { get; set; }

    public short? SortOrder { get; set; }

    public string Lang { get; set; } = null!;

    public short? DeptOption { get; set; }
}
