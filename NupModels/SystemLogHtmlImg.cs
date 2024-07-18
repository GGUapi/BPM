using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class SystemLogHtmlImg
{
    public int UniqueId { get; set; }

    public string? FromWhere { get; set; }

    public string? SerialId { get; set; }

    public string? ImgFile { get; set; }

    public DateTime? SubmitDate { get; set; }
}
