using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ClassTime
{
    public int Id { get; set; }

    /// <summary>
    /// 班別代碼
    /// </summary>
    public int ClassId { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public string StartTime { get; set; } = null!;

    /// <summary>
    /// 結束時間
    /// </summary>
    public string EndTime { get; set; } = null!;

    /// <summary>
    /// 順序
    /// </summary>
    public int ClassTimeOrder { get; set; }

    public virtual Class Class { get; set; } = null!;
}
