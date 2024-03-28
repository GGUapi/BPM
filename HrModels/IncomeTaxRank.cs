using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxRank
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資上限
    /// </summary>
    public double RankMax { get; set; }

    /// <summary>
    /// 薪資下限
    /// </summary>
    public double RankMin { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
