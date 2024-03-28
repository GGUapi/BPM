using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PayCycle
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 給付日期
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 計薪日期(起)
    /// </summary>
    public DateTime CountBeginDate { get; set; }

    /// <summary>
    /// 計薪日期(迄)
    /// </summary>
    public DateTime CountEndDate { get; set; }

    /// <summary>
    /// 出勤日期(起)
    /// </summary>
    public DateTime DutyBeginDate { get; set; }

    /// <summary>
    /// 出勤日期(迄)
    /// </summary>
    public DateTime DutyEndDate { get; set; }

    /// <summary>
    /// 加班日期(起)
    /// </summary>
    public DateTime OverBeginDate { get; set; }

    /// <summary>
    /// 加班日期(迄)
    /// </summary>
    public DateTime OverEndDate { get; set; }

    /// <summary>
    /// 所得年度
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 計算公司保費負擔
    /// </summary>
    public bool CompanyInsFlag { get; set; }

    /// <summary>
    /// 鎖定註記
    /// </summary>
    public string LockFlag { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 匯率代碼
    /// </summary>
    public DateTime ExchangeRateDate { get; set; }

    public virtual Company Company { get; set; } = null!;
}
