using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LeaveReward
{
    public int Id { get; set; }

    /// <summary>
    /// 特休到期日(起)
    /// </summary>
    public DateTime LeaveBeginDate { get; set; }

    /// <summary>
    /// 特休到期日(迄)
    /// </summary>
    public DateTime LeaveEndDate { get; set; }

    /// <summary>
    /// 例外薪資轉入日
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 薪資批號
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 薪資項目代碼((來自參數檔)
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 轉代金倍率(來自參數檔)
    /// </summary>
    public double RewardRate { get; set; }

    /// <summary>
    /// 遞延期限(月)
    /// </summary>
    public double DeferredTerm { get; set; }

    /// <summary>
    /// 核定幣別
    /// </summary>
    public int CheckCurrencyId { get; set; }

    /// <summary>
    /// 發薪幣別
    /// </summary>
    public int PayCurrencyId { get; set; }

    /// <summary>
    /// 狀態
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 公司別
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Currency CheckCurrency { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual ICollection<LeaveRewardDetail> LeaveRewardDetails { get; set; } = new List<LeaveRewardDetail>();

    public virtual Currency PayCurrency { get; set; } = null!;

    public virtual SalaryItem SalaryItem { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
