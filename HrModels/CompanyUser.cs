using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CompanyUser
{
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 使用者代碼
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// 薪資類別代碼
    /// </summary>
    public int? SalaryTypeId { get; set; }

    /// <summary>
    /// 出勤類別代碼
    /// </summary>
    public int? DutyTypeId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual SalaryType? DutyType { get; set; }

    public virtual SalaryType? SalaryType { get; set; }

    public virtual User User { get; set; } = null!;
}
