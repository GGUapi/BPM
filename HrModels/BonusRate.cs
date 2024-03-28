using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BonusRate
{
    public int Id { get; set; }

    /// <summary>
    /// 獎金年月
    /// </summary>
    public string BonusYearMonth { get; set; } = null!;

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 績效參數值
    /// </summary>
    public double RateValue { get; set; }

    public virtual Dept Dept { get; set; } = null!;
}
