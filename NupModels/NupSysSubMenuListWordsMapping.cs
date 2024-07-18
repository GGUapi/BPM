using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSubMenuListWordsMapping
{
    public int UniqueId { get; set; }

    public string? PserialId { get; set; }

    public string? SerialId { get; set; }

    public string? ShowStr { get; set; }

    public string? Language { get; set; }

    public string? System { get; set; }

    public string? SystemName { get; set; }

    public string? BaseIp { get; set; }

    public string? SsoUrl { get; set; }

    public string? LogoutUrl { get; set; }

    public string? NotifyUrl { get; set; }

    public string? TodoUrl { get; set; }

    public int? SortNo { get; set; }

    public int? Enabled { get; set; }

    public string? ItMessage { get; set; }

    public string? SystemKey { get; set; }

    public int? PermissionTime { get; set; }
}
