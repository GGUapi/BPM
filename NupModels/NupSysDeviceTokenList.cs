using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysDeviceTokenList
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? AccountId { get; set; }

    public string? AccountName { get; set; }

    public string? DeviceToken { get; set; }

    public string? GoogleDeviceToken { get; set; }

    public string? Notify { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? Status { get; set; }

    public string? ReviewContent { get; set; }

    public string? Reviewer { get; set; }

    public string? ReviewerName { get; set; }

    public DateTime? ReviewDate { get; set; }

    public int? SendMailTag { get; set; }

    public DateTime? SendMailDate { get; set; }

    public string? DeviceId { get; set; }

    public int? SendAdminMailTag { get; set; }

    public DateTime? SendAdminMailDate { get; set; }
}
