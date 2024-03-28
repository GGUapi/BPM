using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpAbsentSignStep
{
    public int Id { get; set; }

    public int EmpAbsentRelayId { get; set; }

    public int SignStep { get; set; }

    public int EmpDataId { get; set; }

    public DateTime AssignedDate { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public virtual EmpAbsentRelay EmpAbsentRelay { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
