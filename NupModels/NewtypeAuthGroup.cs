using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NewtypeAuthGroup
{
    public string GroupId { get; set; } = null!;

    public string? Name { get; set; }

    public string? State { get; set; }
}
