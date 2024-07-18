using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enSysWorkCalendarCatalog
{
    public string CatalogId { get; set; } = null!;

    public byte? Disabled { get; set; }

    public string? DisplayName { get; set; }

    public double? OffsetUtc { get; set; }

    public string? TimeZoneId { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
