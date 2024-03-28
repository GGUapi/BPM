using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class HeadCount
{
    public int Id { get; set; }

    public string Hcmonth { get; set; } = null!;

    public int EmpDataId { get; set; }

    public int DeptId { get; set; }

    public int CostId { get; set; }

    public int HireId { get; set; }

    public double? Regular { get; set; }

    public double? Expats { get; set; }

    public double? Trainees { get; set; }

    public double? Hcactual { get; set; }

    public double? Hcbudget { get; set; }

    public double? HclastYear { get; set; }

    public double? Casual { get; set; }

    public double? ContractStaff { get; set; }

    public double? Overtime { get; set; }

    public double? Tfteactual { get; set; }

    public double? Tftebudget { get; set; }

    public double? TftelastYear { get; set; }

    public double? Uftevacation { get; set; }

    public double? UftepaidLeave { get; set; }

    public double? Ufteoffinlieu { get; set; }

    public double? Pfteactual { get; set; }

    public double? PftelastYear { get; set; }

    public double? MjheadCount { get; set; }

    public double? LeaveDayTotalTaken { get; set; }

    public double? WorkingDay { get; set; }

    public virtual Cost Cost { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual Hire Hire { get; set; } = null!;
}
