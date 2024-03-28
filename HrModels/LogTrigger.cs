using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LogTrigger
{
    public Guid Id { get; set; }

    public string? Dbname { get; set; }

    public string? Recoder { get; set; }

    public string? Istype { get; set; }

    public DateTime? Updatedate { get; set; }
}
