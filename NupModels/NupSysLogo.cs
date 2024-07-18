using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLogo
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public string? LogoIcon { get; set; }

    public string? LogoIconLinkSystem { get; set; }

    public string? LogoIconLink { get; set; }

    public string? LogoIconBgcolor { get; set; }

    public string? BannerFont { get; set; }

    public string? BannerFontColor { get; set; }

    public string? BannerIcon { get; set; }

    public string? BannerBgcolor { get; set; }

    public int? Enabled { get; set; }

    public string? LogoutPage { get; set; }

    public string? LogoutPageSystem { get; set; }

    public string? LogoIconMobileLinkSystem { get; set; }

    public string? LogoIconMobileLink { get; set; }

    public string? SystemType { get; set; }
}
