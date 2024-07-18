using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLviewPage
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public int? Enabled { get; set; }

    public string? Language { get; set; }

    public string? NeedAuth { get; set; }

    public int? OpenType { get; set; }

    public string? OpenId { get; set; }

    public string? OpenName { get; set; }

    public string? OpenSavedValue { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }

    public int? Sort { get; set; }

    public string? AdminId { get; set; }

    public string? AdminName { get; set; }

    public string? AdminSavedValue { get; set; }

    public int? MobileShow { get; set; }

    public string? SystemType { get; set; }
}
