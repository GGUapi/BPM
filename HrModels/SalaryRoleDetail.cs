using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryRoleDetail
{
    /// <summary>
    /// 自動流水號(PK)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 薪資角色標準代碼
    /// </summary>
    public int SalaryRoleId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    public virtual SalaryItem SalaryItem { get; set; } = null!;

    public virtual SalaryRole SalaryRole { get; set; } = null!;
}
