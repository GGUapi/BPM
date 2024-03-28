using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SocialRate
{
    public int Id { get; set; }

    /// <summary>
    /// 社保險種ID
    /// </summary>
    public int SocialTypeId { get; set; }

    /// <summary>
    /// 社保對象ID
    /// </summary>
    public int SocialIdentityId { get; set; }

    /// <summary>
    /// 個人提撥率
    /// </summary>
    public decimal PersonalRate { get; set; }

    /// <summary>
    /// 個人負擔加計
    /// </summary>
    public decimal PersonalAdd { get; set; }

    /// <summary>
    /// 公司提撥率
    /// </summary>
    public decimal CompanyRate { get; set; }

    /// <summary>
    /// 公司負擔加計
    /// </summary>
    public decimal CompanyAdd { get; set; }

    /// <summary>
    /// 薪資平均上限
    /// </summary>
    public decimal SalaryAvgMax { get; set; }

    /// <summary>
    /// 薪資平均下限
    /// </summary>
    public decimal SalaryAvgMin { get; set; }

    /// <summary>
    /// 啟用日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual SocialIdentity SocialIdentity { get; set; } = null!;

    public virtual SocialType SocialType { get; set; } = null!;
}
