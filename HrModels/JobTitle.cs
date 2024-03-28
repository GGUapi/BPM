using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class JobTitle
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 職稱名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 職稱英文名稱
    /// </summary>
    public string? JobTitleNameEn { get; set; }

    /// <summary>
    /// 職等(起)
    /// </summary>
    public int? GradeStartId { get; set; }

    /// <summary>
    /// 職等(迄)
    /// </summary>
    public int? GradeEndId { get; set; }

    /// <summary>
    /// 公務人員選項
    /// </summary>
    public bool GovEmp { get; set; }

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 評核類別(10=一般人員/20=主管)
    /// </summary>
    public int? TrialEvaluationType { get; set; }

    /// <summary>
    /// 備註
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
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual ICollection<BonusExcludeDept> BonusExcludeDepts { get; set; } = new List<BonusExcludeDept>();

    public virtual ICollection<BonusTypeDetail> BonusTypeDetails { get; set; } = new List<BonusTypeDetail>();

    public virtual ICollection<BonusWeight> BonusWeights { get; set; } = new List<BonusWeight>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DeptJob> DeptJobs { get; set; } = new List<DeptJob>();

    public virtual ICollection<DeptManningDetail> DeptManningDetails { get; set; } = new List<DeptManningDetail>();

    public virtual ICollection<EmpBonu> EmpBonus { get; set; } = new List<EmpBonu>();

    public virtual ICollection<EmpDataWork> EmpDataWorkJobTitles { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDataWork> EmpDataWorkOutJobTitles { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDatum> EmpDatumJobTitles { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDatum> EmpDatumOutJobTitles { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpJobExp> EmpJobExps { get; set; } = new List<EmpJobExp>();

    public virtual ICollection<EmpReporting> EmpReportingJobTitles { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpReporting> EmpReportingOutJobTitles { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual Grade? GradeEnd { get; set; }

    public virtual Grade? GradeStart { get; set; }

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; set; } = new List<SalaryAllowance>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual ICollection<TrialEvaluationRecord> TrialEvaluationRecords { get; set; } = new List<TrialEvaluationRecord>();

    public virtual TrialEvaluationSet? TrialEvaluationSet { get; set; }
}
