using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSearchFilterWordsMapping
{
    public int AutoCounter { get; set; }

    public string? SearchUniqueId { get; set; }

    public string? FilterField { get; set; }

    public string? FilterFieldName { get; set; }

    public string? Lang { get; set; }
}
