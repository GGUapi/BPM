using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxRate
{
    public int Id { get; set; }

    /// <summary>
    /// 等級上限
    /// </summary>
    public int? GradeMax { get; set; }

    /// <summary>
    /// 等級下限
    /// </summary>
    public int GradeMin { get; set; }

    /// <summary>
    /// 扣繳率
    /// </summary>
    public double TaxRate { get; set; }

    /// <summary>
    /// 累進保證金
    /// </summary>
    public int ProgressiveMargin { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
