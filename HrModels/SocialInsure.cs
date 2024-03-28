using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SocialInsure
{
    public int Id { get; set; }

    public string SocialInsureNo { get; set; } = null!;

    /// <summary>
    /// 投保金額(For 北京)
    /// </summary>
    public decimal Insure { get; set; }

    /// <summary>
    /// 薪資上限(For 北京)
    /// </summary>
    public decimal SalaryMax { get; set; }

    /// <summary>
    /// 薪資下限(For 北京)
    /// </summary>
    public decimal SalaryMin { get; set; }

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
}
