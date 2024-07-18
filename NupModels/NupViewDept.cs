using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupViewDept
{
    public string? ParentDept { get; set; }

    public string DeptId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public short? Version { get; set; }

    public byte? Enabled { get; set; }

    public string CompanyId { get; set; } = null!;

    public string? HrCode { get; set; }

    public short? SortOrder { get; set; }
}
