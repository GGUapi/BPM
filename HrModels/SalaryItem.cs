using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryItem
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 薪資項目名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 週期
    /// </summary>
    public string? SalaryItemCycle { get; set; }

    /// <summary>
    /// 給付方式
    /// </summary>
    public string? PayWay { get; set; }

    /// <summary>
    /// 給付金額
    /// </summary>
    public int PayAmount { get; set; }

    /// <summary>
    /// 薪資項目類別
    /// </summary>
    public string? SalaryItemType { get; set; }

    /// <summary>
    /// 加減項
    /// </summary>
    public string? Operator { get; set; }

    public bool SalaryBase { get; set; }

    /// <summary>
    /// 加班基礎
    /// </summary>
    public bool OvertimeBase { get; set; }

    /// <summary>
    /// 請假基礎
    /// </summary>
    public bool AbsentBase { get; set; }

    /// <summary>
    /// 勞保基礎
    /// </summary>
    public bool LaborBase { get; set; }

    /// <summary>
    /// 健保基礎
    /// </summary>
    public bool HealthBase { get; set; }

    /// <summary>
    /// 退休金基礎
    /// </summary>
    public bool RetireBase { get; set; }

    /// <summary>
    /// 福利金基礎
    /// </summary>
    public bool WelfareBase { get; set; }

    /// <summary>
    /// 年終獎金基礎
    /// </summary>
    public bool YearBase { get; set; }

    /// <summary>
    /// 健保補充保費基礎
    /// </summary>
    public bool HealthAddBase { get; set; }

    /// <summary>
    /// 經濟部報表歸屬(y:經常性/n:非經常性/o:加班費/e:非薪資)
    /// </summary>
    public string? ReportType { get; set; }

    /// <summary>
    /// 扣繳率
    /// </summary>
    public double? TaxRate { get; set; }

    /// <summary>
    /// 公式
    /// </summary>
    public string? Formula { get; set; }

    /// <summary>
    /// 計算公式
    /// </summary>
    public string? CalFormula { get; set; }

    /// <summary>
    /// 計算小數位數
    /// </summary>
    public int? Scale { get; set; }

    /// <summary>
    /// 薪資項目群組
    /// </summary>
    public int? SalaryItemGroupId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<CasualCycle> CasualCycles { get; set; } = new List<CasualCycle>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyInsure> CompanyInsures { get; set; } = new List<CompanyInsure>();

    public virtual ICollection<EmpEnforceDatum> EmpEnforceData { get; set; } = new List<EmpEnforceDatum>();

    public virtual ICollection<EmpRestReward> EmpRestRewards { get; set; } = new List<EmpRestReward>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<LeaveReward> LeaveRewards { get; set; } = new List<LeaveReward>();

    public virtual ICollection<PayItem> PayItems { get; set; } = new List<PayItem>();

    public virtual ICollection<PerfectAttCycle> PerfectAttCycles { get; set; } = new List<PerfectAttCycle>();

    public virtual ICollection<RestReward> RestRewards { get; set; } = new List<RestReward>();

    public virtual ICollection<SalaryAcct> SalaryAccts { get; set; } = new List<SalaryAcct>();

    public virtual ICollection<SalaryAcctsGroupDetail> SalaryAcctsGroupDetails { get; set; } = new List<SalaryAcctsGroupDetail>();

    public virtual ICollection<SalaryAcctsPtge> SalaryAcctsPtges { get; set; } = new List<SalaryAcctsPtge>();

    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; set; } = new List<SalaryAllowance>();

    public virtual ICollection<SalaryCheckWork> SalaryCheckWorks { get; set; } = new List<SalaryCheckWork>();

    public virtual ICollection<SalaryCheck> SalaryChecks { get; set; } = new List<SalaryCheck>();

    public virtual SalaryItemGroup? SalaryItemGroup { get; set; }

    public virtual ICollection<SalaryPay> SalaryPays { get; set; } = new List<SalaryPay>();

    public virtual ICollection<SalaryRoleDetail> SalaryRoleDetails { get; set; } = new List<SalaryRoleDetail>();
}
