using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAcctsPtge
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaaryItemId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 成本中心代碼
    /// </summary>
    public int? CostCenterStdId { get; set; }

    /// <summary>
    /// 薪資項目彙總類別代碼
    /// </summary>
    public int? SalaryAcctsGroupId { get; set; }

    /// <summary>
    /// DLI/DL
    /// </summary>
    public int Dlidl { get; set; }

    /// <summary>
    /// 金額
    /// </summary>
    public double Amount { get; set; }

    /// <summary>
    /// 計薪單號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual CostCenterStd? CostCenterStd { get; set; }

    public virtual Dept Dept { get; set; } = null!;

    public virtual SalaryItem SalaaryItem { get; set; } = null!;

    public virtual SalaryAcctsGroup? SalaryAcctsGroup { get; set; }
}
