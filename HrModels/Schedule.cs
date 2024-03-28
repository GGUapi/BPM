using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Schedule
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 班表名稱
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
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpSchedule> EmpSchedules { get; set; } = new List<EmpSchedule>();

    public virtual ICollection<ScheduleSub> ScheduleSubs { get; set; } = new List<ScheduleSub>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
