using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class VwEmpDatum
{
    public int Id { get; set; }

    public string EmpId { get; set; } = null!;

    public string EmpName { get; set; } = null!;

    public string? EmpNameEn { get; set; }

    public int DeptId { get; set; }

    public string? DeptCode { get; set; }

    public string? DeptName { get; set; }

    public string? DeptNameEn { get; set; }

    public string? JobTitleCode { get; set; }

    public string? JobTitleName { get; set; }

    public string? JobTitleNameEn { get; set; }

    public DateTime Birthday { get; set; }

    public DateTime AssumeDate { get; set; }

    public DateTime? LeaveDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CompanyEmail { get; set; }
}
