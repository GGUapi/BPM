using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PayCalculateLog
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

    public string? Message { get; set; }

    public string? FullException { get; set; }

    public string? Flag { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    /// <summary>
    /// 計薪開始時間
    /// </summary>
    public DateTime ExeStartDate { get; set; }

    /// <summary>
    /// 計薪結束時間
    /// </summary>
    public DateTime? ExeEndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;
}
