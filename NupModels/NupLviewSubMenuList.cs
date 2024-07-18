using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLviewSubMenuList
{
    public string? ParentMenuId { get; set; }

    public string? MenuId { get; set; }

    public string? ShowStr { get; set; }

    public string? Url { get; set; }

    public int? SortNo { get; set; }

    public int? VisibleTag { get; set; }

    public string? NeedAuth { get; set; }

    public string? Language { get; set; }

    public int? OpenType { get; set; }

    public int? OpenId { get; set; }

    public string? OpenName { get; set; }

    public string? OpenSavedValue { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }
}
