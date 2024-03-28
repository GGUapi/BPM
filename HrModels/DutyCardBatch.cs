using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyCardBatch
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public DateTime? ExcuteDate { get; set; }

    public string? Path { get; set; }

    public string? Message { get; set; }

    public virtual Company Company { get; set; } = null!;
}
