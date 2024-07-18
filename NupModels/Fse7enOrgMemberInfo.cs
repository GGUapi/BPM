using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgMemberInfo
{
    public string AccountId { get; set; } = null!;

    public string? Password { get; set; }

    public string? DisplayName { get; set; }

    public string? Agent1st { get; set; }

    public string? Agent2nd { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? MidInitial { get; set; }

    public string? Description { get; set; }

    public string? OfficeName { get; set; }

    public string? TelephoneNumber { get; set; }

    public string? OtherTelephone { get; set; }

    public string? Email { get; set; }

    public string? HomePage { get; set; }

    public string? OtherHomePage { get; set; }

    public string? Country { get; set; }

    public string? CountryName { get; set; }

    public int? CountryCode { get; set; }

    public string? State { get; set; }

    public string? City { get; set; }

    public string? StreetAddress { get; set; }

    public string? Zip { get; set; }

    public string? PostOfficeBox { get; set; }

    public string? HomePhone { get; set; }

    public string? OtherHomePhone { get; set; }

    public string? Pager { get; set; }

    public string? OtherPager { get; set; }

    public string? Mobile { get; set; }

    public string? OtherMobile { get; set; }

    public string? Fax { get; set; }

    public string? OtherFax { get; set; }

    public string? IpPhone { get; set; }

    public string? OtherIpPhone { get; set; }

    public string? Info { get; set; }

    public string? Title { get; set; }

    public string? Department { get; set; }

    public string? Company { get; set; }

    public string? Manager { get; set; }

    public string? DirectReports { get; set; }

    public DateTime? WhenCreated { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? WhoChanged { get; set; }

    public int? PartnerFlag { get; set; }

    public string? RelatedTags { get; set; }

    public string? Photograph { get; set; }

    public string? Stamp { get; set; }

    public string? DefaultLang { get; set; }

    public int? DefaultTimezone { get; set; }

    public int? LockFlag { get; set; }

    public DateTime? PwChangeDate { get; set; }

    public int? AccessErrorCount { get; set; }

    public string? SystemId { get; set; }

    public string? SecureId { get; set; }

    public string? ClassId { get; set; }

    public string? ViewCompanyName { get; set; }

    public string? ViewCompanyId { get; set; }

    public string? DeviceToken { get; set; }

    public DateTime? Birthday { get; set; }

    public string? GoogleId { get; set; }

    public string? GooglePsw { get; set; }

    public byte? Terminated { get; set; }

    public DateTime? OnlineDate { get; set; }

    public int? OpenFlag { get; set; }

    public int? ChangePswtag { get; set; }

    public string? GoogleDeviceToken { get; set; }

    public string? AdAccount { get; set; }

    public string? Nickname { get; set; }

    public string? SessionId { get; set; }

    public byte? KickPriority { get; set; }

    public DateTime? LockDate { get; set; }

    public string? WeChatId { get; set; }

    public int? OutsideIp { get; set; }

    public int? AuthSequence { get; set; }

    public string? WebSocketId { get; set; }

    public int? DefaultTimezoneId { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public string? AzureAccount { get; set; }

    public string? LoginValidToken { get; set; }

    public string? LdapServer { get; set; }

    public string? FcmdeviceToken { get; set; }
}
