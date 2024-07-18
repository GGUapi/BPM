using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiSapprofile
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? Server { get; set; }

    public string? Client { get; set; }

    public string? SysId { get; set; }

    public string? SysNum { get; set; }

    public string? Id { get; set; }

    public string? Password { get; set; }

    public string? Saprouter { get; set; }

    public int? Enabled { get; set; }

    public string? Dpssapid { get; set; }

    public string? Language { get; set; }
}
