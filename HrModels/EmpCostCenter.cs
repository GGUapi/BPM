using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpCostCenter
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 成本中心
    /// </summary>
    public int CostCenterStdId { get; set; }

    /// <summary>
    /// 比例%
    /// </summary>
    public int Proportion { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual CostCenterStd CostCenterStd { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
