using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class HealthRateExp
{
    public int Id { get; set; }

    /// <summary>
    /// 投保金額(起)
    /// </summary>
    public double InsureBegin { get; set; }

    /// <summary>
    /// 投保金額(迄)
    /// </summary>
    public double InsureEnd { get; set; }

    /// <summary>
    /// 補助費率
    /// </summary>
    public double Rate { get; set; }

    /// <summary>
    /// 政府補助
    /// </summary>
    public double Subsidy { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
