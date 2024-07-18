using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupEmailManagement
{
    public int UniqueId { get; set; }

    public string? CreateFrom { get; set; }

    public string? Subject { get; set; }

    public string? Content { get; set; }

    public string? FromList { get; set; }

    public string? ToList { get; set; }

    public string? CcList { get; set; }

    public string? BccList { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? SendMailTime { get; set; }

    public int? SendCounter { get; set; }

    public int? Result { get; set; }

    public string? ErrMsg { get; set; }
}
