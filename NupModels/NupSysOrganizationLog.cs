using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysOrganizationLog
{
    public int UniqueId { get; set; }

    public string? DeptId { get; set; }

    public string? DeptName { get; set; }

    public string? AccountId { get; set; }

    public string? AccountName { get; set; }

    public string? Type { get; set; }

    public string? Action { get; set; }

    public string? SerialId { get; set; }

    public string? SerialName { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? Ip { get; set; }
}
