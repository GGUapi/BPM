using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysOtpkey
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? OtpKey { get; set; }

    public string? AccountId { get; set; }

    public DateTime? CreateDate { get; set; }
}
