using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class F7organLviewCurrRole
{
    public long AutoCounter { get; set; }

    public string? RoleId { get; set; }

    public string? AtomId { get; set; }

    public byte? AtomType { get; set; }

    public string? DisplayName { get; set; }

    public short? Version { get; set; }

    public string? AtomName { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? ChangedName { get; set; }

    public string Lang { get; set; } = null!;
}
