using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAcctsGroupDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資項目彙總類別主檔代碼
    /// </summary>
    public int SalaryAcctsGroupId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    public virtual SalaryAcctsGroup SalaryAcctsGroup { get; set; } = null!;

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
