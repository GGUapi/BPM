using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class AbsentYearGrade
{
    public int Id { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int AbsentId { get; set; }

    /// <summary>
    /// 年資屆滿
    /// </summary>
    public double CareerYear { get; set; }

    /// <summary>
    /// 可休假數
    /// </summary>
    public int HolidayNumber { get; set; }

    public virtual Absent Absent { get; set; } = null!;
}
