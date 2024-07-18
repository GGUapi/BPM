using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgRoleStruct
{
    public long AutoCounter { get; set; }

    public string? RoleId { get; set; }

    public string? AtomId { get; set; }

    public byte? AtomType { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
