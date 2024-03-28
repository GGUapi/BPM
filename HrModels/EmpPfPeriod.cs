using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpPfPeriod
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 期別代碼
    /// </summary>
    public string PrCode { get; set; } = null!;

    /// <summary>
    /// 說明
    /// </summary>
    public string PrName { get; set; } = null!;

    /// <summary>
    /// 說明
    /// </summary>
    public string? Desription { get; set; }

    /// <summary>
    /// 期別起始日
    /// </summary>
    public string PrStartDate { get; set; } = null!;

    /// <summary>
    /// 期別終止日
    /// </summary>
    public string PrEndDate { get; set; } = null!;

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }
}
