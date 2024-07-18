using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiViewRegularExpression
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? RegularExpression { get; set; }

    public int? IsLocalization { get; set; }

    public string Type { get; set; } = null!;
}
