using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiAccountList
{
    public string AccountId { get; set; } = null!;

    public string? Password { get; set; }

    public byte? Status { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastModifyTime { get; set; }

    public string? RoleId { get; set; }
}
