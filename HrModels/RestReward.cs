using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RestReward
{
    public int Id { get; set; }

    /// <summary>
    /// 補休年月(當月1號)
    /// </summary>
    public DateTime RestBeginDate { get; set; }

    /// <summary>
    /// 補休年月(該月月底)
    /// </summary>
    public DateTime RestEndDate { get; set; }

    /// <summary>
    /// 計薪年月(當月1號)
    /// </summary>
    public DateTime SalaryBeginDate { get; set; }

    /// <summary>
    /// 計薪年月(該月月底)
    /// </summary>
    public DateTime SalaryEndDate { get; set; }

    /// <summary>
    /// 表單編號(不與PayCycle關聯)
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 薪資項目代碼((來自參數檔)
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 補休轉遞延上限(來自參數檔)
    /// </summary>
    public double DeferredRate { get; set; }

    /// <summary>
    /// 補休轉代金倍率(來自參數檔)
    /// </summary>
    public double RewardRate { get; set; }

    /// <summary>
    /// 遞延期限(月)
    /// </summary>
    public int DeferredTerm { get; set; }

    public string? Status { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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

    /// <summary>
    /// 弊別代碼
    /// </summary>
    public int CheckCurrencyId { get; set; }

    /// <summary>
    /// 發薪幣別
    /// </summary>
    public int PayCurrencyId { get; set; }

    public virtual Currency CheckCurrency { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual Currency PayCurrency { get; set; } = null!;

    public virtual ICollection<RestRewardDetail> RestRewardDetails { get; set; } = new List<RestRewardDetail>();

    public virtual SalaryItem SalaryItem { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
