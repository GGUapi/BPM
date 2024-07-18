using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiRegularExpression
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? RegularExpression { get; set; }
}
