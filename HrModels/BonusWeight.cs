using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BonusWeight
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 獎金年月
    /// </summary>
    public string BonusYearMonth { get; set; } = null!;

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 權數
    /// </summary>
    public double WeightsValue { get; set; }

    public virtual JobTitle JobTitle { get; set; } = null!;
}
