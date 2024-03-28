using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class WorkCalendarHoliday
{
    public int Id { get; set; }

    /// <summary>
    /// 行事曆代碼
    /// </summary>
    public int WorkCalendarId { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int TimetableId { get; set; }

    /// <summary>
    /// 是否影響循環
    /// </summary>
    public bool CycleFlag { get; set; }

    /// <summary>
    /// 休假日期
    /// </summary>
    public DateTime HolidayDate { get; set; }

    public virtual Timetable Timetable { get; set; } = null!;

    public virtual WorkCalendar WorkCalendar { get; set; } = null!;
}
