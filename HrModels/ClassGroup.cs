using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ClassGroup
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 班別群組名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 循環方式
    /// </summary>
    public string ClassGroupCycle { get; set; } = null!;

    /// <summary>
    /// 假日循環
    /// </summary>
    public bool HolidayCycle { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpScheduleDetail> EmpScheduleDetails { get; set; } = new List<EmpScheduleDetail>();

    public virtual ICollection<ScheduleSubDetail> ScheduleSubDetails { get; set; } = new List<ScheduleSubDetail>();

    public virtual ICollection<ScheduleSub> ScheduleSubs { get; set; } = new List<ScheduleSub>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
