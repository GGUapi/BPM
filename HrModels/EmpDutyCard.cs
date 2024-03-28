using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDutyCard
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 是否為正式卡
    /// </summary>
    public bool FormalCard { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string CardNo { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 是否比對
    /// </summary>
    public bool CompareFlag { get; set; }

    /// <summary>
    /// 卡片編號
    /// </summary>
    public string? CardTypeNo { get; set; }

    /// <summary>
    /// 月工時
    /// </summary>
    public bool DutyMonth { get; set; }

    /// <summary>
    /// 曠職轉假單
    /// </summary>
    public bool Awl { get; set; }

    /// <summary>
    /// 加班超時轉加班單
    /// </summary>
    public bool Otot { get; set; }

    /// <summary>
    /// 月工時代碼
    /// </summary>
    public int? DutyMonthId { get; set; }

    /// <summary>
    /// 扣款金額
    /// </summary>
    public int? DebitAmount { get; set; }

    public virtual DutyMonth? DutyMonthNavigation { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
