using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpChangeDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 員工異動主檔代碼
    /// </summary>
    public int? EmpChangeId { get; set; }

    /// <summary>
    /// 異動原因
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// 異動後資料
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// 原始資料
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// 資料類別
    /// </summary>
    public string? ValueType { get; set; }

    /// <summary>
    /// 異動註記
    /// </summary>
    public string? ChangeFlag { get; set; }

    public virtual EmpChange? EmpChange { get; set; }
}
