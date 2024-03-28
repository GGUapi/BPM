using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SysEventLog
{
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 使用者代碼
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Controller
    /// </summary>
    public string Controller { get; set; } = null!;

    /// <summary>
    /// Action
    /// </summary>
    public string Action { get; set; } = null!;

    /// <summary>
    /// 使用者IP
    /// </summary>
    public string LoginIp { get; set; } = null!;

    /// <summary>
    /// 交易時間
    /// </summary>
    public DateTime TransDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
