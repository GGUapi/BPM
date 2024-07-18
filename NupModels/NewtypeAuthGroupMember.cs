using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NewtypeAuthGroupMember
{
    public string GroupId { get; set; } = null!;

    public string ObjectId { get; set; } = null!;

    public string Id { get; set; } = null!;

    public string SecondId { get; set; } = null!;

    public short? HasChildren { get; set; }
}
