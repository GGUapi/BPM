using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgFormDelegateAgent
{
    public long AutoCounter { get; set; }

    public string? DelegateId { get; set; }

    public string? AtomId { get; set; }

    public byte? AtomType { get; set; }

    public short? SortOrder { get; set; }

    public short? Version { get; set; }

    public short? Frequency { get; set; }

    public short? DateType { get; set; }

    public short? DateSequence { get; set; }

    public short? DateValue { get; set; }

    public short? DateMonth { get; set; }

    public DateTime? TimeStart { get; set; }

    public DateTime? TimeEnd { get; set; }

    public byte? EntireDay { get; set; }

    public DateTime? PeriodStart { get; set; }

    public DateTime? PeriodEnd { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
