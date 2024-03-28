using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Email
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 主旨
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// 內容
    /// </summary>
    public string? MailContent { get; set; }

    /// <summary>
    /// 收件者Email
    /// </summary>
    public string EmailAddress { get; set; } = null!;

    /// <summary>
    /// 收件者
    /// </summary>
    public string Recipient { get; set; } = null!;

    /// <summary>
    /// 狀態(0:未發送/1:發送成功/99:發送失敗)
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 重寄次數
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// 發送日期時間
    /// </summary>
    public DateTime? SendDate { get; set; }

    /// <summary>
    /// 信件來源
    /// </summary>
    public string? EmailSource { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 計薪批號ID
    /// </summary>
    public int? PayCycleId { get; set; }

    /// <summary>
    /// 寄送通知識別UID
    /// </summary>
    public Guid? NotifyUid { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 建立日期時間
    /// </summary>
    public DateTime CreateDate { get; set; }

    public virtual ICollection<EmailUpload> EmailUploads { get; set; } = new List<EmailUpload>();
}
