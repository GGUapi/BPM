using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enSysNonWorkday
{
    public string NonWorkId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public short? Frequency { get; set; }

    public short? DateType { get; set; }

    public short? DateSequence { get; set; }

    public short? DateValue { get; set; }

    public short? DateMonth { get; set; }

    public DateTime? OnceDate { get; set; }

    public DateTime? EndDate { get; set; }

    public byte? Terminable { get; set; }

    public string? CountryName { get; set; }

    public decimal? OffsetUtc { get; set; }

    public byte? Disabled { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? CatalogId { get; set; }
}
