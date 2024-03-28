using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class GlobalNumber
{
    /// <summary>
    /// 自動流水號
    /// </summary>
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
    /// 起始值
    /// </summary>
    public int InitialNumber { get; set; }

    /// <summary>
    /// 自動註記
    /// </summary>
    public bool AutoFlag { get; set; }

    /// <summary>
    /// 目前前置
    /// </summary>
    public string? CurrentPreFix { get; set; }

    /// <summary>
    /// 目前編號
    /// </summary>
    public int CurrentNumber { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<GlobalNumberCurrent> GlobalNumberCurrents { get; set; } = new List<GlobalNumberCurrent>();

    public virtual ICollection<GlobalNumberRule> GlobalNumberRules { get; set; } = new List<GlobalNumberRule>();
}
