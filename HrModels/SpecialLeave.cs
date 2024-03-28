using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SpecialLeave
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int TimetableId { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int AbsentId { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Absent Absent { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual Timetable Timetable { get; set; } = null!;
}
