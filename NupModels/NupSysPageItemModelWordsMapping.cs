using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysPageItemModelWordsMapping
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? SerialId { get; set; }

    public string? Word { get; set; }

    public string? Language { get; set; }
}
