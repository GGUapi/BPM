using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CompanyDatum
{
    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 公司地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 公司電話區碼
    /// </summary>
    public string? TelArea { get; set; }

    /// <summary>
    /// 公司電話
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 公司傳真區碼
    /// </summary>
    public string? FaxArea { get; set; }

    /// <summary>
    /// 公司傳真號碼
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// 公司網址
    /// </summary>
    public string? WebSite { get; set; }

    /// <summary>
    /// 統一編號
    /// </summary>
    public string? UnifiedNo { get; set; }

    /// <summary>
    /// 負責人姓名
    /// </summary>
    public string? BossName { get; set; }

    /// <summary>
    /// 資本額
    /// </summary>
    public string? Capital { get; set; }

    /// <summary>
    /// 勞保投保單位代碼
    /// </summary>
    public string? LaborNo { get; set; }

    /// <summary>
    /// 健保投保單位代碼
    /// </summary>
    public string? HealthNo { get; set; }

    /// <summary>
    /// 公司全名
    /// </summary>
    public string? CompanyFullName { get; set; }

    /// <summary>
    /// 公司英文名稱
    /// </summary>
    public string? CompanyNameEn { get; set; }

    /// <summary>
    /// 公司英文地址
    /// </summary>
    public string? AddressEn { get; set; }

    /// <summary>
    /// 公司Logo檔路徑
    /// </summary>
    public string? LogoPath { get; set; }

    /// <summary>
    /// 公司設立日期
    /// </summary>
    public DateTime? RegisterDate { get; set; }

    /// <summary>
    /// 公司說明
    /// </summary>
    public string? Memo { get; set; }

    public virtual Company Company { get; set; } = null!;
}
