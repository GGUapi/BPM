using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpScheduleDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 員工班表主檔代碼
    /// </summary>
    public int EmpScheduleId { get; set; }

    /// <summary>
    /// 行事曆代碼
    /// </summary>
    public int WorkCalendarId { get; set; }

    /// <summary>
    /// 班別群組代碼
    /// </summary>
    public int ClassGroupId { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime ExcuteDate { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int TimetableId { get; set; }

    /// <summary>
    /// 班別代碼
    /// </summary>
    public int? ClassId { get; set; }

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

    public virtual Class? Class { get; set; }

    public virtual ClassGroup ClassGroup { get; set; } = null!;

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelays { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertime> EmpOvertimes { get; set; } = new List<EmpOvertime>();

    public virtual EmpSchedule EmpSchedule { get; set; } = null!;

    public virtual ICollection<EmpScheduleTime> EmpScheduleTimes { get; set; } = new List<EmpScheduleTime>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();

    public virtual Timetable Timetable { get; set; } = null!;

    public virtual WorkCalendar WorkCalendar { get; set; } = null!;
}
