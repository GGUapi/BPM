using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpJobExp
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工編號識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 單位識別碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 職稱識別碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 本職日期(起)
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 本職日期(迄)
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 工作職掌
    /// </summary>
    public string? JobDutie { get; set; }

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

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;
}
