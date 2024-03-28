using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ScheduleSubDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 子班表代碼
    /// </summary>
    public int ScheduleSubId { get; set; }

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

    public virtual Class? Class { get; set; }

    public virtual ClassGroup ClassGroup { get; set; } = null!;

    public virtual ScheduleSub ScheduleSub { get; set; } = null!;

    public virtual Timetable Timetable { get; set; } = null!;

    public virtual WorkCalendar WorkCalendar { get; set; } = null!;
}
