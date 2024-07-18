using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysDeviceTokenPermit
{
    public int UniqueId { get; set; }

    public string? AccountId { get; set; }

    public string? DeviceId { get; set; }
}
