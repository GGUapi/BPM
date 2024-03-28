using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAcctsTran
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資項目彙總類別主檔代碼
    /// </summary>
    public int? SalaryAcctsGroupId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int? CostId { get; set; }

    /// <summary>
    /// DR/DC
    /// </summary>
    public string? Drdc { get; set; }

    /// <summary>
    /// 交易類別
    /// </summary>
    public string? AccType { get; set; }

    /// <summary>
    /// 會計科目
    /// </summary>
    public string? Glaccount { get; set; }

    /// <summary>
    /// 會計科目名稱
    /// </summary>
    public string? Glname { get; set; }

    /// <summary>
    /// 數值
    /// </summary>
    public double? Amount { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Cost? Cost { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual SalaryAcctsGroup? SalaryAcctsGroup { get; set; }
}
