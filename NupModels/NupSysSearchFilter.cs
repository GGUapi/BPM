using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSearchFilter
{
    public int AutoCounter { get; set; }

    public string SearchUniqueId { get; set; } = null!;

    public string FilterField { get; set; } = null!;

    public string FilterFieldName { get; set; } = null!;

    public string? FilterType { get; set; }

    public string? FilterCompare { get; set; }

    public int? IsFixedModel { get; set; }

    public int? IsMultiple { get; set; }

    public int? Sort { get; set; }
}
