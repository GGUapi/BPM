using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ErmOptionGroup
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 管理者專用
    /// </summary>
    public bool IsAdmin { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 公司別
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<ErmOption> ErmOptions { get; set; } = new List<ErmOption>();
}
