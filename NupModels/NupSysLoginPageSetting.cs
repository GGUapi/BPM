using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLoginPageSetting
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? LogoIcon { get; set; }

    public string? PageName { get; set; }

    public string? BannerFont { get; set; }

    public string? BannerFontColor { get; set; }

    public string? BannerIcon { get; set; }

    public string? BannerBgcolor { get; set; }

    public string? BackgroundImg { get; set; }

    public string? Notify { get; set; }

    public string? WebStyle { get; set; }

    public int? Enabled { get; set; }
}
