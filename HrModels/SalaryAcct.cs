using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAcct
{
    public int Id { get; set; }

    /// <summary>
    /// 成本中心代碼
    /// </summary>
    public int CostCenterStdId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int CostId { get; set; }

    /// <summary>
    /// DR/CR
    /// </summary>
    public string Drcr { get; set; } = null!;

    /// <summary>
    /// 會計科目
    /// </summary>
    public string Glaccount { get; set; } = null!;

    /// <summary>
    /// 會計科目名稱
    /// </summary>
    public string? Glname { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public string? Sapassign { get; set; }

    public string? Sapcontent { get; set; }

    /// <summary>
    /// 業務範圍
    /// </summary>
    public string? Sapscope { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Cost Cost { get; set; } = null!;

    public virtual CostCenterStd CostCenterStd { get; set; } = null!;

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
