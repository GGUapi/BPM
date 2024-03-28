using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TempEmp
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 員工別
    /// </summary>
    public string? TempEmpType { get; set; }

    /// <summary>
    /// 員工姓名
    /// </summary>
    public string? TempEmpName { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int? JobTitleId { get; set; }

    /// <summary>
    /// 職務代碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 職等代碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 工作地點代碼
    /// </summary>
    public int? WorkLocationId { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? Flag { get; set; }

    /// <summary>
    /// 投保薪資
    /// </summary>
    public string? Salary { get; set; }

    /// <summary>
    /// 職災投保薪資
    /// </summary>
    public string? SalaryHurt { get; set; }

    /// <summary>
    /// 公司負擔金額
    /// </summary>
    public double? LoadC { get; set; }

    /// <summary>
    /// 個人負擔金額
    /// </summary>
    public double? LoadP { get; set; }

    /// <summary>
    /// 保額
    /// </summary>
    public double? LoadG { get; set; }

    /// <summary>
    /// 暫存編號
    /// </summary>
    public int? TempId { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double? WorkHours { get; set; }

    /// <summary>
    /// 到職日
    /// </summary>
    public DateTime? AssumeDate { get; set; }

    /// <summary>
    /// 離職日
    /// </summary>
    public DateTime? LeaveDate { get; set; }

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public int? NationId { get; set; }

    /// <summary>
    /// 員工別代碼
    /// </summary>
    public int? EmpTypeId { get; set; }

    /// <summary>
    /// EndSalary
    /// </summary>
    public string? EndSalary { get; set; }

    /// <summary>
    /// 眷屬數
    /// </summary>
    public int? MemNum { get; set; }

    /// <summary>
    /// MID
    /// </summary>
    public string? Mid { get; set; }

    /// <summary>
    /// 免稅時數
    /// </summary>
    public double? NtaxHour { get; set; }

    /// <summary>
    /// 應稅時數
    /// </summary>
    public double? TaxHour { get; set; }

    /// <summary>
    /// Eat Exp
    /// </summary>
    public int? EatExp { get; set; }

    /// <summary>
    /// 雇用別代碼
    /// </summary>
    public int? HireId { get; set; }

    /// <summary>
    /// 行事曆代碼
    /// </summary>
    public int? WorkCalendarId { get; set; }

    /// <summary>
    /// 班別群組代碼
    /// </summary>
    public int? ClassGroupId { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int? TimetableId { get; set; }

    /// <summary>
    /// 班別代碼
    /// </summary>
    public int? ClassId { get; set; }

    /// <summary>
    /// 班表代碼
    /// </summary>
    public int? ScheduleId { get; set; }

    /// <summary>
    /// 子班表代碼
    /// </summary>
    public int? ScheduleSubId { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime? ExcuteDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int? CompanyId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ClassGroup? ClassGroup { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual EmpType? EmpType { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Schedule? Schedule { get; set; }

    public virtual ScheduleSub? ScheduleSub { get; set; }

    public virtual Timetable? Timetable { get; set; }

    public virtual WorkCalendar? WorkCalendar { get; set; }

    public virtual WorkLocation? WorkLocation { get; set; }
}
