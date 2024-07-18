using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class IsoAuth
{
    public int UniqueId { get; set; }

    public string? AccountId { get; set; }

    public int? IsoAuth1 { get; set; }

    public int? IsoAuth2 { get; set; }

    public int? IsoAuth3 { get; set; }

    public int? IsoAuth4 { get; set; }

    public int? IsoAuth5 { get; set; }

    public int? IsoAuth6 { get; set; }

    public int? IsoAuth7 { get; set; }

    public int? IsoAuth8 { get; set; }

    public int? IsoAuth9 { get; set; }

    public int? IsoAuth10 { get; set; }

    public int? CheckFlag { get; set; }

    public string? SqlString { get; set; }

    public string? GroupSql { get; set; }

    public string? GroupId { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? IpList { get; set; }

    public string? MacList { get; set; }

    public string? ModifyId { get; set; }

    public string? ModifyName { get; set; }

    public DateTime? ModifyTime { get; set; }

    public DateTime? AccessTime { get; set; }

    public string? SessionId { get; set; }

    public string? KmAuth { get; set; }

    public int? MyPageFlag { get; set; }

    public int? KmCheckFlag { get; set; }

    public string? KmSqlString { get; set; }
}
