using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BatchSchedule
{
    /// <summary>
    /// 自動流水號(PK)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 計薪單號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 計薪類別
    /// </summary>
    public string CalculateType { get; set; } = null!;

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 是否執行中
    /// </summary>
    public bool ExecFlag { get; set; }

    public DateTime? ExcuteDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;
}
