using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSignDept
{
    public int Id { get; set; }

    public string EmployeeNo { get; set; } = null!;

    public int? EmpDataId { get; set; }

    public string? CompanyCode { get; set; }

    public int? CompanyId { get; set; }

    public string? SignDepartmentCode { get; set; }

    public string? SignDepartmentName { get; set; }

    public string? ParentDepartmentList { get; set; }

    public DateTime? CreateDate { get; set; }
}
