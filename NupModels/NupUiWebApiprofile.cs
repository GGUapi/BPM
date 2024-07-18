using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiWebApiprofile
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? VariableName { get; set; }

    public string? VariableValue { get; set; }

    public int? Enabled { get; set; }

    public string? Url { get; set; }
}
