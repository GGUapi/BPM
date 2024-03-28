using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpLang
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 語文能力代碼
    /// </summary>
    public int? LangId { get; set; }

    /// <summary>
    /// 聽
    /// </summary>
    public string? Listening { get; set; }

    /// <summary>
    /// 說
    /// </summary>
    public string? Speaking { get; set; }

    /// <summary>
    /// 讀
    /// </summary>
    public string? Reading { get; set; }

    /// <summary>
    /// 寫
    /// </summary>
    public string? Writing { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual Lang? Lang { get; set; }
}
