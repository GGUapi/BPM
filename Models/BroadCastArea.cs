using System;
using System.Collections.Generic;

namespace SyscomBPM.Models;

public partial class BroadCastArea
{
    public int Id { get; set; }

    public string Desc { get; set; } = null!;

    public int Sort { get; set; }
}
