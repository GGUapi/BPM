using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysMarquee
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public string? Marquee { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? Sort { get; set; }

    public int? Status { get; set; }

    public string? WhoCreat { get; set; }

    public DateTime? WhenCreat { get; set; }

    public string? WhoChange { get; set; }

    public DateTime? WhenChange { get; set; }

    public string? SystemType { get; set; }
}
