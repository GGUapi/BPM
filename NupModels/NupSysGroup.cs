using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysGroup
{
    public string GroupId { get; set; } = null!;

    public string? GroupName { get; set; }

    public string? OpenId { get; set; }

    public string? AdminId { get; set; }

    public int? OpenType { get; set; }

    public int? Enabled { get; set; }

    public int? SortNo { get; set; }

    public string? OpenName { get; set; }

    public string? OpenValue { get; set; }

    public string? OpenSavedValue { get; set; }

    public string? OpenCompanyId { get; set; }

    public string? OpenCompanyName { get; set; }

    public string? AdminName { get; set; }

    public string? AdminValue { get; set; }

    public string? AdminSavedValue { get; set; }

    public string? MemberValue { get; set; }

    public string? MemberName { get; set; }

    public string? MemberSavedValue { get; set; }

    public string? Creater { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? Editor { get; set; }

    public DateTime? EditTime { get; set; }

    public int? Personal { get; set; }
}
