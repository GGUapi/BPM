using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpIdlist
{
    public int Id { get; set; }

    /// <summary>
    /// 員工編號
    /// </summary>
    public string EmpId { get; set; } = null!;

    /// <summary>
    /// 是否使用
    /// </summary>
    public string UsedType { get; set; } = null!;

    /// <summary>
    /// 取用日
    /// </summary>
    public DateTime? UsedDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
