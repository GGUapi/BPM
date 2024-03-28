using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpProjectCost
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 計費年月
    /// </summary>
    public string PayYearMonth { get; set; } = null!;

    /// <summary>
    /// 總計
    /// </summary>
    public decimal TotalNumber { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpProjectCostDetail> EmpProjectCostDetails { get; set; } = new List<EmpProjectCostDetail>();
}
