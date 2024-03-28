using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SocialIdentity
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 員工類別名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpSocialDetail> EmpSocialDetails { get; set; } = new List<EmpSocialDetail>();

    public virtual ICollection<SocialRate> SocialRates { get; set; } = new List<SocialRate>();
}
