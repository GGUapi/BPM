using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ScheduleChangeLog
{
    public int Id { get; set; }

    /// <summary>
    /// 異動內容
    /// </summary>
    public string? ChangeContent { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;
}
