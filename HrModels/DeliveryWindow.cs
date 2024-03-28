using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryWindow
{
    public int Id { get; set; }

    /// <summary>
    /// 送件對象
    /// </summary>
    public int DeliveryObjectId { get; set; }

    /// <summary>
    /// 聯絡窗口
    /// </summary>
    public string ContactName { get; set; } = null!;

    /// <summary>
    /// 聯絡人手機
    /// </summary>
    public string? ContactMobile { get; set; }

    /// <summary>
    /// 聯絡人電話
    /// </summary>
    public string? ContactTel { get; set; }

    /// <summary>
    /// 聯絡人emial
    /// </summary>
    public string? ContactEmail { get; set; }

    /// <summary>
    /// 其他聯絡方式
    /// </summary>
    public string? ContactOther { get; set; }

    /// <summary>
    /// 啟用/停用
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    public virtual DeliveryObject DeliveryObject { get; set; } = null!;

    public virtual ICollection<RecruitJob> RecruitJobs { get; set; } = new List<RecruitJob>();
}
