using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpProjectCostDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 專案成本主檔ID
    /// </summary>
    public int EmpProjectCostId { get; set; }

    /// <summary>
    /// 項次
    /// </summary>
    public int Sort { get; set; }

    public string CostTarget { get; set; } = null!;

    /// <summary>
    /// 部門ID
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 專案ID
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// 比例或者工時
    /// </summary>
    public decimal Proportion { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual EmpProjectCost EmpProjectCost { get; set; } = null!;

    public virtual Project? Project { get; set; }
}
