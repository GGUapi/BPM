using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLviewPersonalMenu
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? MenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuCss { get; set; }

    public string? MenuIcon { get; set; }

    public string? MenuUrl { get; set; }

    public string? MenuUrlTarget { get; set; }

    public int? MenuSortNo { get; set; }

    public int? MenuEnabled { get; set; }

    public string? Language { get; set; }

    public string? NeedAuth { get; set; }

    public int? OpenType { get; set; }

    public string? OpenId { get; set; }

    public string? OpenName { get; set; }

    public string? OpenSavedValue { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }

    public string? SystemType { get; set; }
}
