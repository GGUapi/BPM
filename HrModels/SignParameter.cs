using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SignParameter
{
    public int Id { get; set; }

    /// <summary>
    /// 參數檢查名稱
    /// </summary>
    public string CheckName { get; set; } = null!;

    /// <summary>
    /// 參數名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 參數值
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
