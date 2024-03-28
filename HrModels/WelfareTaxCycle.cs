using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class WelfareTaxCycle
{
    public int Id { get; set; }

    /// <summary>
    /// 所得彙整批號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 所得年度
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 所得開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 所得結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 稅籍資料代碼
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 資料鎖定
    /// </summary>
    public bool LockFlag { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新者代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立者代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
