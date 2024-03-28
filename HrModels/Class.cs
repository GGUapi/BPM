using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Class
{
    public int Id { get; set; }

    /// <summary>
    /// 班別名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 班別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    public int? ClassCategoryId { get; set; }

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
    /// 上班緩衝時間
    /// </summary>
    public int? WorkBuffer { get; set; }

    /// <summary>
    /// 遲到時間
    /// </summary>
    public int? LateTime { get; set; }

    /// <summary>
    /// 早退時間
    /// </summary>
    public int? EarlyLeaveTime { get; set; }

    /// <summary>
    /// 彈性上班時間
    /// </summary>
    public double? FlexibleTime { get; set; }

    /// <summary>
    /// 本勞津貼最小時數
    /// </summary>
    public double? LocalMinHours { get; set; }

    /// <summary>
    /// 本勞津貼
    /// </summary>
    public double? LocalMoney { get; set; }

    /// <summary>
    /// 外勞津貼最小時數
    /// </summary>
    public double? ForeignMinHours { get; set; }

    /// <summary>
    /// 外勞津貼
    /// </summary>
    public double? ForeignMoney { get; set; }

    /// <summary>
    /// 是否啟用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<CasualForm> CasualForms { get; set; } = new List<CasualForm>();

    public virtual ClassCategory? ClassCategory { get; set; }

    public virtual ICollection<ClassTime> ClassTimes { get; set; } = new List<ClassTime>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DutyResult> DutyResults { get; set; } = new List<DutyResult>();

    public virtual ICollection<EmpClassChange> EmpClassChangeClassAfters { get; set; } = new List<EmpClassChange>();

    public virtual ICollection<EmpClassChange> EmpClassChangeClassBefores { get; set; } = new List<EmpClassChange>();

    public virtual ICollection<EmpScheduleDetail> EmpScheduleDetails { get; set; } = new List<EmpScheduleDetail>();

    public virtual ICollection<ScheduleSubDetail> ScheduleSubDetails { get; set; } = new List<ScheduleSubDetail>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
