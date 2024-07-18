using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enTepFavoriteGroupMember
{
    public int AutoCounter { get; set; }

    public int? GroupCounter { get; set; }

    public string? DeptId { get; set; }

    public string? UserId { get; set; }

    public int? SortNo { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }
}
