using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RestRewardDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 補休轉遞延主檔代碼
    /// </summary>
    public int RestRewardId { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 尚可休時數
    /// </summary>
    public double CanUseCountOrg { get; set; }

    /// <summary>
    /// 暫保留可休時數
    /// </summary>
    public double? CanUseCountReserve { get; set; }

    /// <summary>
    /// 可轉代金時數
    /// </summary>
    public double CanUseCountTrans { get; set; }

    /// <summary>
    /// 實核可用數
    /// </summary>
    public double CanUseCount { get; set; }

    /// <summary>
    /// 原代金金額
    /// </summary>
    public double RewardOrg { get; set; }

    /// <summary>
    /// 實際代金金額
    /// </summary>
    public double Reward { get; set; }

    /// <summary>
    /// 時薪
    /// </summary>
    public double HourlyWage { get; set; }

    /// <summary>
    /// 原加班單ID
    /// </summary>
    public int? EmpOverTimeId { get; set; }

    /// <summary>
    /// 原補休核假檔ID
    /// </summary>
    public int? EmpHolidayId { get; set; }

    /// <summary>
    /// 加班轉代金時數1 
    /// </summary>
    public double? H1 { get; set; }

    /// <summary>
    /// 加班轉代金時數2 
    /// </summary>
    public double? H2 { get; set; }

    /// <summary>
    /// 加班轉代金時數3 
    /// </summary>
    public double? H3 { get; set; }

    /// <summary>
    /// 加班轉代金時數4 
    /// </summary>
    public double? H4 { get; set; }

    /// <summary>
    /// 加班轉代金時數5 
    /// </summary>
    public double? H5 { get; set; }

    /// <summary>
    /// 各級加班費率1
    /// </summary>
    public double? Rate1 { get; set; }

    /// <summary>
    /// 各級加班費率2
    /// </summary>
    public double? Rate2 { get; set; }

    /// <summary>
    /// 各級加班費率3
    /// </summary>
    public double? Rate3 { get; set; }

    /// <summary>
    /// 各級加班費率4
    /// </summary>
    public double? Rate4 { get; set; }

    /// <summary>
    /// 各級加班費率5
    /// </summary>
    public double? Rate5 { get; set; }

    /// <summary>
    /// 狀態   null:試算階段  y:已轉入補休遞延
    /// </summary>
    public string? RestStatus { get; set; }

    /// <summary>
    /// 狀態   null:試算階段  y:已轉入例外薪資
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

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpHoliday? EmpHoliday { get; set; }

    public virtual EmpOvertime? EmpOverTime { get; set; }

    public virtual RestReward RestReward { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
