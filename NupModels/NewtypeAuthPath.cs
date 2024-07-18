using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NewtypeAuthPath
{
    public string ObjectId { get; set; } = null!;

    public string Id { get; set; } = null!;

    public string SecondId { get; set; } = null!;

    public string? AuthPath { get; set; }
}
