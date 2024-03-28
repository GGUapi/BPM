using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmailUpload
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Email識別碼
    /// </summary>
    public int EmailId { get; set; }

    /// <summary>
    /// 順序
    /// </summary>
    public int Ordering { get; set; }

    /// <summary>
    /// 檔案名稱
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// 附件檔案
    /// </summary>
    public byte[]? FileData { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    public virtual Email Email { get; set; } = null!;
}
