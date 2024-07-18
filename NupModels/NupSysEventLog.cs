using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysEventLog
{
    public int UniqueId { get; set; }

    public string? CompanyId { get; set; }

    public string? AccountId { get; set; }

    public string? EventSearilId { get; set; }

    public string? Event { get; set; }

    public string? EventStatus { get; set; }

    public DateTime? EventDate { get; set; }

    public string? ErrorMessage { get; set; }

    public string? Ip { get; set; }
}
