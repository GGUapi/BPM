using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ExcelSetting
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
    /// 檔案名稱
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 新名稱
    /// </summary>
    public string NewName { get; set; } = null!;
}
