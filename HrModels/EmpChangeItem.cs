using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpChangeItem
{
    public int Id { get; set; }

    /// <summary>
    /// 異動員工代碼
    /// </summary>
    public int? EmpChangeId { get; set; }

    /// <summary>
    /// 異動項目
    /// </summary>
    public string? ChangeItem { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime? ExpireDate { get; set; }

    public virtual EmpChange? EmpChange { get; set; }
}
