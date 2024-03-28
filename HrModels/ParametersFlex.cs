using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ParametersFlex
{
    public int Id { get; set; }

    /// <summary>
    /// 參數集主檔代碼
    /// </summary>
    public int ParametersId { get; set; }

    public string? Segment01 { get; set; }

    public string? Segment02 { get; set; }

    public string? Segment03 { get; set; }

    public string? Segment04 { get; set; }

    public string? Segment05 { get; set; }

    public string? Segment06 { get; set; }

    public string? Segment07 { get; set; }

    public string? Segment08 { get; set; }

    public string? Segment09 { get; set; }

    public string? Segment10 { get; set; }

    public int? Attribute01 { get; set; }

    public int? Attribute02 { get; set; }

    public int? Attribute03 { get; set; }

    public int? Attribute04 { get; set; }

    public int? Attribute05 { get; set; }

    public int? Attribute06 { get; set; }

    public int? Attribute07 { get; set; }

    public int? Attribute08 { get; set; }

    public int? Attribute09 { get; set; }

    public int? Attribute10 { get; set; }

    public DateTime? Date01 { get; set; }

    public DateTime? Date02 { get; set; }

    public DateTime? Date03 { get; set; }

    public DateTime? Date04 { get; set; }

    public DateTime? Date05 { get; set; }

    public DateTime? Date06 { get; set; }

    public DateTime? Date07 { get; set; }

    public DateTime? Date08 { get; set; }

    public DateTime? Date09 { get; set; }

    public DateTime? Date10 { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual User CreateUser { get; set; } = null!;

    public virtual Parameter1 Parameters { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
