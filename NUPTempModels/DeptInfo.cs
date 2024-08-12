using System;
using System.Collections.Generic;

namespace SyscomBPM.NUPTempModels;

public partial class DeptInfo
{
    public string DeptId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? PartnerManager { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? HrCode { get; set; }

    public string? Remark { get; set; }
}
