using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Currency
{
    /// <summary>
    /// 自動流水號
    /// </summary>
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
    /// 計算小數位數
    /// </summary>
    public int Scale { get; set; }

    /// <summary>
    /// 本位幣
    /// </summary>
    public bool CurrencyBase { get; set; }

    /// <summary>
    /// 保險管理專用貨幣
    /// </summary>
    public bool InsureBase { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<Bank> Banks { get; set; } = new List<Bank>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpRestReward> EmpRestRewards { get; set; } = new List<EmpRestReward>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<ExchangeRate> ExchangeRates { get; set; } = new List<ExchangeRate>();

    public virtual ICollection<LeaveReward> LeaveRewardCheckCurrencies { get; set; } = new List<LeaveReward>();

    public virtual ICollection<LeaveReward> LeaveRewardPayCurrencies { get; set; } = new List<LeaveReward>();

    public virtual ICollection<PerfectAttCycle> PerfectAttCycles { get; set; } = new List<PerfectAttCycle>();

    public virtual ICollection<RestReward> RestRewardCheckCurrencies { get; set; } = new List<RestReward>();

    public virtual ICollection<RestReward> RestRewardPayCurrencies { get; set; } = new List<RestReward>();

    public virtual ICollection<SalaryCheck> SalaryCheckCheckCurrencies { get; set; } = new List<SalaryCheck>();

    public virtual ICollection<SalaryCheck> SalaryCheckPayCurrencies { get; set; } = new List<SalaryCheck>();

    public virtual ICollection<SalaryCheckWork> SalaryCheckWorkCheckCurrencies { get; set; } = new List<SalaryCheckWork>();

    public virtual ICollection<SalaryCheckWork> SalaryCheckWorkPayCurrencies { get; set; } = new List<SalaryCheckWork>();

    public virtual ICollection<SalaryPay> SalaryPayCheckCurrencies { get; set; } = new List<SalaryPay>();

    public virtual ICollection<SalaryPay> SalaryPayPayCurrencies { get; set; } = new List<SalaryPay>();
}
