using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryObject
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 公司名稱
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// 統一編號
    /// </summary>
    public string? UnifiedNo { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 電話號碼
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 傳真號碼
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// 網址
    /// </summary>
    public string? WebSite { get; set; }

    /// <summary>
    /// 負責人
    /// </summary>
    public string? BossName { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 公司別
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DeliveryDatum> DeliveryData { get; set; } = new List<DeliveryDatum>();

    public virtual ICollection<DeliveryWindow> DeliveryWindows { get; set; } = new List<DeliveryWindow>();

    public virtual ICollection<RecruitJob> RecruitJobs { get; set; } = new List<RecruitJob>();
}
