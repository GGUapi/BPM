using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysMobileAuthList
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? Type { get; set; }

    public string? OpenId { get; set; }

    public string? OpenName { get; set; }

    public string? OpenSavedValue { get; set; }

    public DateTime? LoginStartTime { get; set; }

    public DateTime? LoginEndTime { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? CreaterId { get; set; }
}
