using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupViewMenuControl
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? MenuType { get; set; }

    public string? MenuId { get; set; }

    public int ExternalWeb { get; set; }

    public string? BaseIp { get; set; }

    public string? LoadMenuUrl { get; set; }

    public int? SortNo { get; set; }

    public int? Enabled { get; set; }

    public string? SystemType { get; set; }
}
