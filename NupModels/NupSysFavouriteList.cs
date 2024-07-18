using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysFavouriteList
{
    public int UniqueId { get; set; }

    public string? OwnerId { get; set; }

    public string? PgroupId { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public int? FavouriteTag { get; set; }

    public string? SerialId { get; set; }

    public int? SortNo { get; set; }

    public DateTime? LastChangeDate { get; set; }

    public string? LastChanger { get; set; }

    public int? Enabled { get; set; }
}
