using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LicenseType
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 證照種類代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 證照種類名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpLicense> EmpLicenses { get; set; } = new List<EmpLicense>();

    public virtual ICollection<PromotionLicenseType> PromotionLicenseTypes { get; set; } = new List<PromotionLicenseType>();
}
