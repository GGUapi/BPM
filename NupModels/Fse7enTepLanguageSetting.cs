using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepLanguageSetting
{
    public string LanguageId { get; set; } = null!;

    public string? LanguageName { get; set; }

    public byte? EnableFlag { get; set; }

    public byte? DefaultFlag { get; set; }

    public short? SortId { get; set; }
}
