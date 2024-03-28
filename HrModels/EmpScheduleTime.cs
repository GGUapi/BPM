using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpScheduleTime
{
    public int Id { get; set; }

    /// <summary>
    /// 員工班表明細ID
    /// </summary>
    public int EmpScheduleDetailId { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime ExcuteDate { get; set; }

    /// <summary>
    /// 順序
    /// </summary>
    public int TimeOrder { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public string? EndTime { get; set; }

    /// <summary>
    /// 用餐時間1(起)
    /// </summary>
    public string? DiningBegin1 { get; set; }

    /// <summary>
    /// 用餐時間1(迄)
    /// </summary>
    public string? DiningEnd1 { get; set; }

    /// <summary>
    /// 用餐時間2(起)
    /// </summary>
    public string? DiningBegin2 { get; set; }

    /// <summary>
    /// 用餐時間2(迄)
    /// </summary>
    public string? DiningEnd2 { get; set; }

    /// <summary>
    /// 用餐時間3(起)
    /// </summary>
    public string? DiningBegin3 { get; set; }

    /// <summary>
    /// 用餐時間3(迄)
    /// </summary>
    public string? DiningEnd3 { get; set; }

    /// <summary>
    /// 用餐時間4(起)
    /// </summary>
    public string? DiningBegin4 { get; set; }

    /// <summary>
    /// 用餐時間4(迄)
    /// </summary>
    public string? DiningEnd4 { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double WorkHours { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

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

    public virtual EmpScheduleDetail EmpScheduleDetail { get; set; } = null!;
}
