using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLogHistoryPw
{
    public int UniqueId { get; set; }

    public string? AccountId { get; set; }

    public string? PasswordHistory { get; set; }

    public DateTime? PasswordChangeDate { get; set; }

    public string? Ip { get; set; }
}
