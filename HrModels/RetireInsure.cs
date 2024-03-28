using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RetireInsure
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 級數
    /// </summary>
    public string RetireInsureNo { get; set; } = null!;

    /// <summary>
    /// 提撥金額
    /// </summary>
    public double InsureAmount { get; set; }

    /// <summary>
    /// 薪資上限
    /// </summary>
    public int? SalaryMax { get; set; }

    /// <summary>
    /// 薪資下限
    /// </summary>
    public int SalaryMin { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
