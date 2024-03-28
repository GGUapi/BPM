using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LeaveRewardDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 特休轉遞延主檔代碼
    /// </summary>
    public int LeaveRewardId { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 原補休核假檔ID
    /// </summary>
    public int EmpHolidayId { get; set; }

    /// <summary>
    /// 1:遞延 0:轉代金
    /// </summary>
    public bool Deferred { get; set; }

    /// <summary>
    /// 核定已用數
    /// </summary>
    public double? UsedCountOrg { get; set; }

    /// <summary>
    /// 計算後已用數
    /// </summary>
    public double? UsedCountCal { get; set; }

    /// <summary>
    /// 可轉代金時數
    /// </summary>
    public double? CanUseCountTrans { get; set; }

    /// <summary>
    /// 轉代金金額
    /// </summary>
    public double Reward { get; set; }

    /// <summary>
    /// 時薪
    /// </summary>
    public double HourlyWage { get; set; }

    /// <summary>
    /// 是否已轉代金或遞延
    /// </summary>
    public bool Status { get; set; }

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

    public virtual EmpHoliday EmpHoliday { get; set; } = null!;

    public virtual LeaveReward LeaveReward { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
