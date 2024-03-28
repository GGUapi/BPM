using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitLang
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 語文能力代碼
    /// </summary>
    public int LangId { get; set; }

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

    public virtual Lang Lang { get; set; } = null!;

    public virtual RecruitDatum RecruitData { get; set; } = null!;
}
