using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupLoginPage
{
    public int UniqueId { get; set; }

    public string? Category { get; set; }

    public string? Url { get; set; }

    public string? SiUrl { get; set; }

    public string? LogoutUrl { get; set; }

    public int? Status { get; set; }

    public string? AuthType { get; set; }

    public string? Users { get; set; }

    public string? B2bUsers { get; set; }

    public string? CustomerId { get; set; }

    public string? LocationId { get; set; }

    public DateTime? SetupDate { get; set; }

    public string? ReaderVer { get; set; }

    public string? PortalUrl { get; set; }

    public byte? LdapFlag { get; set; }

    public string? LdapUrl { get; set; }

    public string? LdapDomain { get; set; }

    public string? DebugMode { get; set; }

    public string? DbSchema { get; set; }

    public byte? TimeZone { get; set; }

    public string? AutoScript { get; set; }

    public string? BpmUrl { get; set; }

    public string? Site { get; set; }

    public byte? MaintenanceFlag { get; set; }

    public byte? EncodeFlag { get; set; }
}
