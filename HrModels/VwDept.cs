using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class VwDept
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? DeptNameEn { get; set; }

    public int? ManagerEmpDataId { get; set; }

    public string ManagerEmpId { get; set; } = null!;

    public string ManagerEmpName { get; set; } = null!;

    public int? ParentDeptId { get; set; }

    public string ParentDeptCode { get; set; } = null!;

    public string ParentDeptName { get; set; } = null!;

    public string? Description { get; set; }

    public string? DeptAbbr { get; set; }

    public DateTime BeginDate { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public DateTime? CreateDate { get; set; }
}
