using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LaborInsureDay
{
    public int Id { get; set; }

    public int LaborInsureId { get; set; }

    public int CountDays { get; set; }

    public double? PersonalMoney { get; set; }

    public double? CompanyMoney { get; set; }
}
