using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpPfScale
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 考核等級識別碼
    /// </summary>
    public int PfScaleId { get; set; }

    /// <summary>
    /// 考核年度
    /// </summary>
    public int PfScaleYear { get; set; }

    /// <summary>
    /// 考核日期
    /// </summary>
    public DateTime PfScaleDate { get; set; }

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

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual PfScale PfScale { get; set; } = null!;
}
