using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class WorkCalendar
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 工作曆名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 循環設定
    /// </summary>
    public string Cycle { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpScheduleDetail> EmpScheduleDetails { get; set; } = new List<EmpScheduleDetail>();

    public virtual ICollection<ScheduleSubDetail> ScheduleSubDetails { get; set; } = new List<ScheduleSubDetail>();

    public virtual ICollection<ScheduleSub> ScheduleSubs { get; set; } = new List<ScheduleSub>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual ICollection<WorkCalendarHoliday> WorkCalendarHolidays { get; set; } = new List<WorkCalendarHoliday>();
}
