using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CostCenterStd
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 成本中心代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 成本中心名稱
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
    /// 公司別識別碼
    /// </summary>
    public int CompanyId { get; set; }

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

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();

    public virtual ICollection<EmpCostCenter> EmpCostCenters { get; set; } = new List<EmpCostCenter>();

    public virtual ICollection<SalaryAcct> SalaryAccts { get; set; } = new List<SalaryAcct>();

    public virtual ICollection<SalaryAcctsPtge> SalaryAcctsPtges { get; set; } = new List<SalaryAcctsPtge>();
}
