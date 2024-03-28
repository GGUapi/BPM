using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PromotionCycle
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 晉陞批號
    /// </summary>
    public string PromotionNo { get; set; } = null!;

    /// <summary>
    /// 年度
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// 晉陞狀態(10=批號建立/20=產生名單/30=職缺開立/40=晉陞申請/50=晉陞甄審/60=晉陞通知)
    /// </summary>
    public int State { get; set; }

    /// <summary>
    /// 回覆期限
    /// </summary>
    public DateTime? ReplyDate { get; set; }

    /// <summary>
    /// 受理時間(起)
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 受理時間(迄)
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 資料基準日期
    /// </summary>
    public DateTime BaseDate { get; set; }

    /// <summary>
    /// 考評等第連續N年
    /// </summary>
    public int? PfScaleYear { get; set; }

    /// <summary>
    /// 任現職N年以上
    /// </summary>
    public int? PresentYear { get; set; }

    /// <summary>
    /// 符合現職職稱最高職等(0=否/1=是)
    /// </summary>
    public bool Highest { get; set; }

    /// <summary>
    /// 晉陞辦理依據
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 公司別識別碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<PromotionCyclePfScale> PromotionCyclePfScales { get; set; } = new List<PromotionCyclePfScale>();

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<PromotionLicenseType> PromotionLicenseTypes { get; set; } = new List<PromotionLicenseType>();
}
