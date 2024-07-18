using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepLayoutPrintSource
{
    public string KeyId { get; set; } = null!;

    public string? KeyName { get; set; }

    public string? TableName { get; set; }

    public string? ConnName { get; set; }

    public string? FilterName { get; set; }

    public string? System { get; set; }
}
