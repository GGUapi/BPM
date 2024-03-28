using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PromotionLicenseType
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 晉陞批號識別碼
    /// </summary>
    public int PromotionCycleId { get; set; }

    /// <summary>
    /// 證照種類識別碼
    /// </summary>
    public int LicenseTypeId { get; set; }

    /// <summary>
    /// N年以上
    /// </summary>
    public int YearAbove { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual LicenseType LicenseType { get; set; } = null!;

    public virtual PromotionCycle PromotionCycle { get; set; } = null!;
}
