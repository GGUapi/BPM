using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSettingMenuList
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? MenuClass { get; set; }

    public string? MenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuNotify { get; set; }

    public string? MenuIcon { get; set; }

    public string? MenuFontColor { get; set; }

    public string? MenuBgcolor { get; set; }

    public string? MenuUrl { get; set; }

    public string? MenuUrlTarget { get; set; }

    public int? MenuSort { get; set; }

    public int? MenuEnabled { get; set; }

    public int? ShowEnabled { get; set; }
}
