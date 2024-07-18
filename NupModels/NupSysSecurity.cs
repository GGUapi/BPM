using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysSecurity
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public int? SecurityStandbyTime { get; set; }

    public int? SecurityWaitingTime { get; set; }

    public string? SecurityWaitingUrl { get; set; }

    public int? SecurityEnabled { get; set; }

    public int? PassWordSizeLimit { get; set; }

    public string? PassWordCheckType { get; set; }

    public int? AccountLockEnabled { get; set; }

    public int? AccountLockCount { get; set; }

    public int? AccountLockTime { get; set; }

    public int? PassWordChangeEnabled { get; set; }

    public int? PassWordChangeValidDay { get; set; }

    public int? PassWordHistoryEnabled { get; set; }

    public int? PassWordHistoryTimes { get; set; }

    public int? VerifyEnabled { get; set; }

    public int? FirstPasswordNeedChageTag { get; set; }

    public int? IsRepeatLogin { get; set; }

    public int? DeviceTokenCheck { get; set; }

    public string? WebSocketEnabled { get; set; }

    public int? LoginAlertEnable { get; set; }

    public int? MoblieWhiteListEnable { get; set; }

    public int? GpsSecurityEnabled { get; set; }

    public string? LatAndLng { get; set; }

    public int? Radius { get; set; }

    public string? AllowIpSecurity { get; set; }

    public int? IpSecurityEnabled { get; set; }

    public int? OtpEnabled { get; set; }

    public int? MailAuthEnabled { get; set; }

    public int? MobileAuthEnabled { get; set; }

    public int? NotifyCycleTime { get; set; }

    public string? MailAuthCompanyName { get; set; }

    public int? MailAuthUsefulTime { get; set; }
}
