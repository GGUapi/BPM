using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupSysPageItemList
{
    public int UniqueId { get; set; }

    public string? System { get; set; }

    public string? ItemIcon { get; set; }

    public string? EditType { get; set; }

    public string? Type { get; set; }

    public string? PgroupId { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public string? FontColor { get; set; }

    public string? Bgcolor { get; set; }

    public string? Icon { get; set; }

    public string? Url { get; set; }

    public string? UrlTarget { get; set; }

    public string? InsideUrl { get; set; }

    public string? InsideColor { get; set; }

    public int? ColXs { get; set; }

    public int? ColSm { get; set; }

    public int? ColMd { get; set; }

    public int? ColLg { get; set; }

    public int? RowHeight { get; set; }

    public int? Sort { get; set; }

    public int? Enabled { get; set; }

    public int? OnlyOne { get; set; }

    public string? HtmlContent { get; set; }
}
