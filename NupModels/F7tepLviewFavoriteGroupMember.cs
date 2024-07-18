using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class F7tepLviewFavoriteGroupMember
{
    public long AutoCounter { get; set; }

    public int? GroupCounter { get; set; }

    public string? DeptId { get; set; }

    public string? UserId { get; set; }

    public int? SortNo { get; set; }

    public string? DeptName { get; set; }

    public string? MemberName { get; set; }

    public string? TitleCaption { get; set; }

    public byte? IsMainJob { get; set; }

    public string? Photograph { get; set; }

    public string Lang { get; set; } = null!;
}
