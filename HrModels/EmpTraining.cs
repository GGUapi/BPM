using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpTraining
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 課程屬性
    /// </summary>
    public string? CourseAttribute { get; set; }

    /// <summary>
    /// 開班屬性
    /// </summary>
    public string? ClassAttribute { get; set; }

    /// <summary>
    /// 開班名稱
    /// </summary>
    public string? ClassName { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? TrainingBeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? TrainingEndDate { get; set; }

    /// <summary>
    /// 通過狀態
    /// </summary>
    public string? PassStatus { get; set; }

    /// <summary>
    /// 評語
    /// </summary>
    public string? Appraisal { get; set; }

    /// <summary>
    /// 訓練費用
    /// </summary>
    public decimal? TrainingFee { get; set; }

    /// <summary>
    /// 訓練總時數
    /// </summary>
    public int? TrainingHours { get; set; }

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

    public virtual EmpDatum EmpData { get; set; } = null!;
}
