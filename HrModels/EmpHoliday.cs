using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpHoliday
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int AbsentId { get; set; }

    /// <summary>
    /// 可用數
    /// </summary>
    public double CanUseCount { get; set; }

    /// <summary>
    /// 已用數
    /// </summary>
    public double UsedCount { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 資料類別
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 遞延前迄日
    /// </summary>
    public DateTime OrgEndDate { get; set; }

    /// <summary>
    /// 遞延前假別
    /// </summary>
    public int? ExtendAbsentId { get; set; }

    /// <summary>
    /// 遞延數
    /// </summary>
    public double? Deferred { get; set; }

    public bool? UserCreate { get; set; }

    /// <summary>
    /// 加班單ID
    /// </summary>
    public int? OtId { get; set; }

    /// <summary>
    /// 追補加班單ID
    /// </summary>
    public int? WorkAdjId { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    public virtual Absent Absent { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpRestRewardDetail> EmpRestRewardDetails { get; set; } = new List<EmpRestRewardDetail>();

    public virtual ICollection<LeaveRewardDetail> LeaveRewardDetails { get; set; } = new List<LeaveRewardDetail>();

    public virtual EmpOvertime? Ot { get; set; }

    public virtual ICollection<RestRewardDetail> RestRewardDetails { get; set; } = new List<RestRewardDetail>();

    public virtual EmpWorkAdjust? WorkAdj { get; set; }
}
