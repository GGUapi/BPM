using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSocialDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    public int SocialTypeId { get; set; }

    public int SocialIdentityId { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public decimal InsureMoney { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public decimal PersonalMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public decimal CompanyMoney { get; set; }

    /// <summary>
    /// 首次加入
    /// </summary>
    public bool FirstJoinFlag { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual SocialIdentity SocialIdentity { get; set; } = null!;

    public virtual SocialType SocialType { get; set; } = null!;
}
