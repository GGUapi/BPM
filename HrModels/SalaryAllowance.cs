using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAllowance
{
    public int Id { get; set; }

    /// <summary>
    /// 職等代碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int? JobTitleId { get; set; }

    public int? PositionId { get; set; }

    /// <summary>
    /// 職務代碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 薪資
    /// </summary>
    public double? Salary { get; set; }

    /// <summary>
    /// 薪點
    /// </summary>
    public double? Salarybasis { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Position? Position { get; set; }

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
