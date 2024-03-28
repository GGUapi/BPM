using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpAllowance
{
    public int Id { get; set; }

    public int EmpDataId { get; set; }

    public string ClassCategoryCode { get; set; } = null!;

    public DateTime ExecuteDate { get; set; }

    public double Salary { get; set; }

    public string Remark { get; set; } = null!;

    public int CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
