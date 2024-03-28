using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpGeneralHoliday
{
    public int Id { get; set; }

    public int EmpDataId { get; set; }

    public string Year { get; set; } = null!;

    public double? Jan { get; set; }

    public double? Feb { get; set; }

    public double? Mar { get; set; }

    public double? Apr { get; set; }

    public double? May { get; set; }

    public double? Jun { get; set; }

    public double? Jul { get; set; }

    public double? Aug { get; set; }

    public double? Sep { get; set; }

    public double? Oct { get; set; }

    public double? Nov { get; set; }

    public double? Dec { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
