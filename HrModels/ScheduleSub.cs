using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ScheduleSub
{
    public int Id { get; set; }

    /// <summary>
    /// 班表代碼
    /// </summary>
    public int ScheduleId { get; set; }

    /// <summary>
    /// 子班表名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 行事曆代碼
    /// </summary>
    public int WorkCalendarId { get; set; }

    /// <summary>
    /// 班別群組代碼
    /// </summary>
    public int ClassGroupId { get; set; }

    public virtual ClassGroup ClassGroup { get; set; } = null!;

    public virtual ICollection<EmpSchedule> EmpSchedules { get; set; } = new List<EmpSchedule>();

    public virtual Schedule Schedule { get; set; } = null!;

    public virtual ICollection<ScheduleSubDetail> ScheduleSubDetails { get; set; } = new List<ScheduleSubDetail>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual WorkCalendar WorkCalendar { get; set; } = null!;
}
