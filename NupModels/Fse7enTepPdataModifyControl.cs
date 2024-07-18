using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepPdataModifyControl
{
    public int UniqueId { get; set; }

    public string? FieldName { get; set; }

    public byte? ShowFlag { get; set; }

    public byte? ModifyFlag { get; set; }

    public byte? OrgShowFlag { get; set; }

    public byte? OrgModifyFlag { get; set; }

    public byte? EmptyCheck { get; set; }

    public byte? OemptyCheck { get; set; }

    public byte? Adflag { get; set; }

    public byte? OpenFlag { get; set; }
}
