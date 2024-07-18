using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysFavouriteModalType
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public int? OpenType { get; set; }

    public string? OpenId { get; set; }

    public string? OpenName { get; set; }

    public string? OpenSavedValue { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }

    public int? SortNo { get; set; }

    public int? Enabled { get; set; }
}
