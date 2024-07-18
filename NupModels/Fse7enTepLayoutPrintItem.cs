using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepLayoutPrintItem
{
    public string LayoutId { get; set; } = null!;

    public string? LayoutName { get; set; }

    public string? Cdata { get; set; }

    public short? Status { get; set; }

    public string? LayoutWordName { get; set; }

    public string? LayoutWord { get; set; }

    public string? LayoutWordRemark { get; set; }

    public short? IsReadonly { get; set; }

    public string? System { get; set; }
}
