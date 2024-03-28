using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpStayBack
{
    public int Id { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 留停日期
    /// </summary>
    public DateTime? StayDate { get; set; }

    /// <summary>
    /// 複職日期
    /// </summary>
    public DateTime? BackDate { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
