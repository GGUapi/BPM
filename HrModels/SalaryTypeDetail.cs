using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryTypeDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資類別主檔代碼
    /// </summary>
    public int SalaryTypeId { get; set; }

    /// <summary>
    /// 條件
    /// </summary>
    public string Condition { get; set; } = null!;

    /// <summary>
    /// 數值
    /// </summary>
    public string Value { get; set; } = null!;

    public virtual SalaryType SalaryType { get; set; } = null!;
}
