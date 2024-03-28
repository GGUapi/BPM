using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class GlobalNumberRule
{
    public int Id { get; set; }

    /// <summary>
    /// 公用序號檔代碼
    /// </summary>
    public int GlobalNumberId { get; set; }

    /// <summary>
    /// 區段編號
    /// </summary>
    public int SectionNo { get; set; }

    /// <summary>
    /// 區段代碼
    /// </summary>
    public string SectionCode { get; set; } = null!;

    /// <summary>
    /// 區段長度
    /// </summary>
    public int SectionLength { get; set; }

    /// <summary>
    /// 顯示註記
    /// </summary>
    public bool DisplayFlag { get; set; }

    public virtual GlobalNumber GlobalNumber { get; set; } = null!;
}
