using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class GlobalNumberCurrent
{
    public int Id { get; set; }

    /// <summary>
    /// 公用序號檔代碼
    /// </summary>
    public int GlobalNumberId { get; set; }

    /// <summary>
    /// 前置
    /// </summary>
    public string PreFix { get; set; } = null!;

    /// <summary>
    /// 目前編號
    /// </summary>
    public int CurrentNo { get; set; }

    public virtual GlobalNumber GlobalNumber { get; set; } = null!;
}
