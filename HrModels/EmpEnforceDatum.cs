using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpEnforceDatum
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 發薪批號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 發薪淨額
    /// </summary>
    public double ClearSalary { get; set; }

    /// <summary>
    /// 薪資扣款比率
    /// </summary>
    public double EnforceRate { get; set; }

    /// <summary>
    /// 最大總額設定
    /// </summary>
    public double? MaxLimitAmount { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 強制扣款金額
    /// </summary>
    public double EnforceValue { get; set; }

    /// <summary>
    /// 手續費
    /// </summary>
    public double Fee { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpEnforceDetail> EmpEnforceDetails { get; set; } = new List<EmpEnforceDetail>();

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
