using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSsotoken
{
    public int UniqueId { get; set; }

    public string CompanyId { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool Enable { get; set; }
}
