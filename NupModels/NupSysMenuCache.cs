using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysMenuCache
{
    public int UniqueId { get; set; }

    public string? AccountId { get; set; }

    public string? IntranetWebMenuId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? IntranetWebMenuCacheJson { get; set; }

    public string? IntranetWebMenuCacheJsonMobile { get; set; }
}
