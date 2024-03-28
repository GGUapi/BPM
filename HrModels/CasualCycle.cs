using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CasualCycle
{
    public int Id { get; set; }

    /// <summary>
    /// 臨時工計薪批號
    /// </summary>
    public string CasualFormNo { get; set; } = null!;

    /// <summary>
    /// 轉例外薪資生效日
    /// </summary>
    public DateTime CasualPayDate { get; set; }

    /// <summary>
    /// 計薪日期起
    /// </summary>
    public DateTime CountBeginDate { get; set; }

    /// <summary>
    /// 計薪日期迄
    /// </summary>
    public DateTime CountEndDate { get; set; }

    /// <summary>
    /// 資料鎖定標記
    /// </summary>
    public string LockFlag { get; set; } = null!;

    public int? SalaryItem { get; set; }

    public int? SalaryItemCash { get; set; }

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
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual SalaryItem? SalaryItemNavigation { get; set; }

    public virtual User? UpdateUser { get; set; }
}
