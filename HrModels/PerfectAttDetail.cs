using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PerfectAttDetail
{
    /// <summary>
    /// ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 全勤獎金ID
    /// </summary>
    public int PerfectAttId { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 全勤獎金
    /// </summary>
    public decimal PerfectAttAmt { get; set; }

    /// <summary>
    /// 原全勤獎金
    /// </summary>
    public decimal PerfectAttOrg { get; set; }

    /// <summary>
    /// 請假時數
    /// </summary>
    public decimal? AbsentNumber { get; set; }

    /// <summary>
    /// 遲到分鐘數
    /// </summary>
    public decimal? LateTimeNumber { get; set; }

    /// <summary>
    /// 遲到次數
    /// </summary>
    public decimal? LateNumber { get; set; }

    /// <summary>
    /// 補卡次數
    /// </summary>
    public decimal? EsscardNumber { get; set; }

    /// <summary>
    /// 缺卡次數
    /// </summary>
    public decimal? DutyCardNumber { get; set; }

    /// <summary>
    /// 曠職時數
    /// </summary>
    public decimal? Awlnumber { get; set; }

    /// <summary>
    /// 狀態(null:試算階段  y:已轉入例外薪資)
    /// </summary>
    public string? ReWardStatus { get; set; }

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

    public virtual PerfectAttCycle PerfectAtt { get; set; } = null!;
}
