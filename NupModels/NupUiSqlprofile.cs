using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiSqlprofile
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? ServerName { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? DatabaseName { get; set; }

    public int? TimeoutLink { get; set; }

    public int? TimeoutCommand { get; set; }

    public int? Enabled { get; set; }

    public string? DpsdatabaseId { get; set; }

    public string? Dbtype { get; set; }

    public int? Port { get; set; }
}
