using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TempAttachment
{
    /// <summary>
    /// Guid
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 附件上傳時間
    /// </summary>
    public DateTime AttachmentDate { get; set; }

    /// <summary>
    /// 附件檔案名稱
    /// </summary>
    public string? AttachmentFileName { get; set; }

    /// <summary>
    /// 附件副檔名
    /// </summary>
    public string? AttachmentExtension { get; set; }

    /// <summary>
    /// 附件檔案內容
    /// </summary>
    public byte[] AttachmentFileData { get; set; } = null!;

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }
}
