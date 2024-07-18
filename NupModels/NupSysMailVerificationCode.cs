using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysMailVerificationCode
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? AccountId { get; set; }

    public string? VerificationCode { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UserfulDate { get; set; }
}
