using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RoleFunction
{
    /// <summary>
    /// 角色識別碼
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// 功能識別碼
    /// </summary>
    public int FunctionId { get; set; }

    /// <summary>
    /// 可否讀取
    /// </summary>
    public bool CanRead { get; set; }

    /// <summary>
    /// 可否新增
    /// </summary>
    public bool CanCreate { get; set; }

    /// <summary>
    /// 可否異動
    /// </summary>
    public bool CanUpdate { get; set; }

    /// <summary>
    /// 可否刪除
    /// </summary>
    public bool CanDelete { get; set; }

    /// <summary>
    /// 可否匯出
    /// </summary>
    public bool CanExport { get; set; }

    public virtual Function Function { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
