using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeptJobRequire
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 單位識別碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 職稱識別碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 職務識別碼
    /// </summary>
    public int JobFunctionId { get; set; }

    /// <summary>
    /// 資格要求識別碼
    /// </summary>
    public int QualificationsDetailId { get; set; }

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

    public virtual DeptJob DeptJob { get; set; } = null!;

    public virtual QualificationsDetail QualificationsDetail { get; set; } = null!;
}
