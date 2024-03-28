using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TimetableSet
{
    public int Id { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int TimetableId { get; set; }

    /// <summary>
    /// 起始值(小時)
    /// </summary>
    public double StartValue { get; set; }

    /// <summary>
    /// 結束值(小時)
    /// </summary>
    public double EndValue { get; set; }

    /// <summary>
    /// 倍率
    /// </summary>
    public double TimetableSetRate { get; set; }

    /// <summary>
    /// 應稅加班時數1:應稅 0:免稅
    /// </summary>
    public bool? TaxableHours { get; set; }

    public virtual Timetable Timetable { get; set; } = null!;
}
