using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSchedule
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 班表代碼
    /// </summary>
    public int? ScheduleId { get; set; }

    /// <summary>
    /// 子班表代碼
    /// </summary>
    public int? ScheduleSubId { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? EmpScheduleFlag { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual ICollection<EmpScheduleDetail> EmpScheduleDetails { get; set; } = new List<EmpScheduleDetail>();

    public virtual Schedule? Schedule { get; set; }

    public virtual ScheduleSub? ScheduleSub { get; set; }
}
