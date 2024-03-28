using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CostCenter
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 成本中心識別碼
    /// </summary>
    public int CostCenterStdId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 成本中心類別
    /// </summary>
    public string CostCenterType { get; set; } = null!;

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

    public virtual CostCenterStd CostCenterStd { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;
}
