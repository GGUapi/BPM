using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepFavoriteGroup
{
    public int AutoCounter { get; set; }

    public string? DisplayName { get; set; }

    public string? OwnerId { get; set; }

    public int? SortNo { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
