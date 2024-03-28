using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Calendar
{
    public int Id { get; set; }

    /// <summary>
    /// 行事曆代碼
    /// </summary>
    public int WorkCalendarId { get; set; }

    /// <summary>
    /// 日曆日期
    /// </summary>
    public DateTime CalendarDay { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int TimetableId { get; set; }

    public virtual Timetable Timetable { get; set; } = null!;

    public virtual WorkCalendar WorkCalendar { get; set; } = null!;
}
