using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Timetable
{
    public int Id { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 作息類別名稱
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
    /// 是否要上班
    /// </summary>
    public bool WorkFlag { get; set; }

    /// <summary>
    /// 休假類型
    /// </summary>
    public string? OffType { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelays { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertime> EmpOvertimes { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpScheduleDetail> EmpScheduleDetails { get; set; } = new List<EmpScheduleDetail>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<ScheduleSubDetail> ScheduleSubDetails { get; set; } = new List<ScheduleSubDetail>();

    public virtual ICollection<SpecialLeave> SpecialLeaves { get; set; } = new List<SpecialLeave>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual ICollection<TimetableSet> TimetableSets { get; set; } = new List<TimetableSet>();

    public virtual ICollection<WorkCalendarHoliday> WorkCalendarHolidays { get; set; } = new List<WorkCalendarHoliday>();
}
