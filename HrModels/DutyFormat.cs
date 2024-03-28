using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyFormat
{
    public int Id { get; set; }

    /// <summary>
    /// 順序
    /// </summary>
    public int DutyOrder { get; set; }

    /// <summary>
    /// 欄位說明
    /// </summary>
    public string? DutyDesc { get; set; }

    /// <summary>
    /// 轉入欄位名稱
    /// </summary>
    public string LinkFieldName { get; set; } = null!;

    /// <summary>
    /// 資料長度
    /// </summary>
    public int TextLength { get; set; }

    /// <summary>
    /// 資料格式
    /// </summary>
    public string? TextFormat { get; set; }

    /// <summary>
    /// 轉入種類
    /// </summary>
    public string? WayType { get; set; }

    /// <summary>
    /// 上班代碼
    /// </summary>
    public string? OnWayCode { get; set; }

    /// <summary>
    /// 下班代碼
    /// </summary>
    public string? OffWayCode { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public string? BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public string? EndTime { get; set; }

    /// <summary>
    /// 依班別時間往前調整小時數
    /// </summary>
    public int? TrimmingTime { get; set; }

    /// <summary>
    /// 忽略重複刷卡時間
    /// </summary>
    public int? IgnoreTime { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
