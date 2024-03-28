using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitUpload
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 檔案名稱
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 路徑
    /// </summary>
    public string? Href { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    public virtual User? CreateUser { get; set; }

    public virtual RecruitDatum RecruitData { get; set; } = null!;
}
