using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpRestReward
{
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 獎金年月(yyyy/mm)
    /// </summary>
    public string PayYm { get; set; } = null!;

    /// <summary>
    /// 計算日期起
    /// </summary>
    public DateTime RestBegin { get; set; }

    /// <summary>
    /// 計算日期迄
    /// </summary>
    public DateTime RestEnd { get; set; }

    /// <summary>
    /// 例外薪資日期
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 核定幣別
    /// </summary>
    public int CheckCurrencyId { get; set; }

    /// <summary>
    /// 計算flag
    /// </summary>
    public bool CountFlag { get; set; }

    /// <summary>
    /// 計算時間
    /// </summary>
    public DateTime? CountDate { get; set; }

    /// <summary>
    /// 計算結果
    /// </summary>
    public string? CountMsg { get; set; }

    /// <summary>
    /// 單號
    /// </summary>
    public string? FormNo { get; set; }

    public virtual Currency CheckCurrency { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpRestRewardDetail> EmpRestRewardDetails { get; set; } = new List<EmpRestRewardDetail>();

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
