using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ParametersDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 參數集主檔代碼
    /// </summary>
    public int ParametersId { get; set; }

    /// <summary>
    /// 參數名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 參數值欄位名稱
    /// </summary>
    public string FlexField { get; set; } = null!;

    /// <summary>
    /// 順序
    /// </summary>
    public int ParametersDetailOrder { get; set; }

    public virtual Parameter1 Parameters { get; set; } = null!;
}
