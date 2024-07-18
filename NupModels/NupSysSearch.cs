using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSearch
{
    public int AutoCounter { get; set; }

    public string SystemId { get; set; } = null!;

    public string? SystemName { get; set; }

    public string? SearchUniqueId { get; set; }

    public string? WsUrl { get; set; }

    public string Enable { get; set; } = null!;

    public int? SortNo { get; set; }

    public string? OfUrl { get; set; }

    public int? DefaultMonth { get; set; }

    public int? MobileTag { get; set; }

    public int? OpenDefault { get; set; }

    public int ContextFlag { get; set; }

    public int? ExportXlsEnalbe { get; set; }

    public int ChineseConversion { get; set; }
}
