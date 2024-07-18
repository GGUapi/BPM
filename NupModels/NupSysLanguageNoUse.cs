using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLanguageNoUse
{
    public int UniqueId { get; set; }

    public string? LanguageId { get; set; }

    public string? LanguageName { get; set; }

    public int? Enabled { get; set; }

    public int? DefaultLangTag { get; set; }
}
