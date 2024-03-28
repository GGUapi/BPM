using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class NotificationEmailRecipient
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// EMail通知資料Id
    /// </summary>
    public int NotificationEmailId { get; set; }

    /// <summary>
    /// 員工資料Id
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 收件者
    /// </summary>
    public string Recipient { get; set; } = null!;

    /// <summary>
    /// 收件者Email
    /// </summary>
    public string EmailAddress { get; set; } = null!;

    /// <summary>
    /// 是否為員工
    /// </summary>
    public bool IsEmployee { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 建立日期時間
    /// </summary>
    public DateTime CreateDate { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual NotificationEmail NotificationEmail { get; set; } = null!;
}
