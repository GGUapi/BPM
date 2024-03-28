using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PerfectAttCycle
{
    /// <summary>
    /// ID
    /// </summary>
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
    public DateTime AttendanceBegin { get; set; }

    /// <summary>
    /// 計算日期迄
    /// </summary>
    public DateTime AttendanceEnd { get; set; }

    /// <summary>
    /// 例外薪資日期
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 幣別代碼
    /// </summary>
    public int CurrencyId { get; set; }

    /// <summary>
    /// 全勤獎金
    /// </summary>
    public decimal AttendanceAmt { get; set; }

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
    public string? PayFormNo { get; set; }

    /// <summary>
    /// 請假flag
    /// </summary>
    public bool AbsentFlag { get; set; }

    /// <summary>
    /// 請假時數
    /// </summary>
    public decimal? AbsentNumber { get; set; }

    /// <summary>
    /// 遲到分鐘數flag
    /// </summary>
    public bool LateTimeFlag { get; set; }

    /// <summary>
    /// 遲到分鐘數
    /// </summary>
    public decimal? LateTimeNumber { get; set; }

    /// <summary>
    /// 遲到次數flag
    /// </summary>
    public bool LateFlag { get; set; }

    /// <summary>
    /// 遲到次數
    /// </summary>
    public decimal? LateNumber { get; set; }

    /// <summary>
    /// 補卡次數flag
    /// </summary>
    public bool EsscardFlag { get; set; }

    /// <summary>
    /// 補卡次數
    /// </summary>
    public decimal? EsscardNumber { get; set; }

    /// <summary>
    /// 缺卡次數flag
    /// </summary>
    public bool DutyCardFlag { get; set; }

    /// <summary>
    /// 缺卡次數
    /// </summary>
    public decimal? DutyCardNumber { get; set; }

    /// <summary>
    /// 曠職flag
    /// </summary>
    public bool Awlflag { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<PerfectAttDetail> PerfectAttDetails { get; set; } = new List<PerfectAttDetail>();

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
