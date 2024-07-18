using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysLdapsetting
{
    public int UniqueId { get; set; }

    public string? GroupId { get; set; }

    public string? LdapStr { get; set; }

    public string? Domains { get; set; }

    public int? Enabled { get; set; }

    public int? DoubleCheck { get; set; }

    public int? IsValidateAuth { get; set; }

    public int? IsRedirect { get; set; }

    public string? ValidatePage { get; set; }

    public string? LdapServer { get; set; }

    public int? IsDefault { get; set; }

    public int? EnableDbvalidate { get; set; }

    public int? ChangePw { get; set; }

    public string? ContentHtml { get; set; }

    public string? Filter { get; set; }

    public string? AuthType { get; set; }

    public string? AdAccountFormat { get; set; }

    public string? AdminAccount { get; set; }

    public string? AdminPassWord { get; set; }

    public string? UseAdminFilter { get; set; }
}
