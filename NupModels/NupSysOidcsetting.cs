using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysOidcsetting
{
    public int UniqueId { get; set; }

    public string AuthenticationName { get; set; } = null!;

    public string ClientId { get; set; } = null!;

    public string RedirectUri { get; set; } = null!;

    public string PostLogoutRedirectUri { get; set; } = null!;

    public string Authority { get; set; } = null!;

    public string Scope { get; set; } = null!;

    public string ResponseType { get; set; } = null!;

    public string AuthFailedUrl { get; set; } = null!;

    public int? IsRedirect { get; set; }

    public int Enabled { get; set; }
}
