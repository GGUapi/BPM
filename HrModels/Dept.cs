using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Dept
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 單位代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 單位名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 單位英文名稱
    /// </summary>
    public string? DeptNameEn { get; set; }

    /// <summary>
    /// 單位主管員工代碼
    /// </summary>
    public int? ManagerEmpDataId { get; set; }

    /// <summary>
    /// 上層部門代碼
    /// </summary>
    public int? ParentDeptId { get; set; }

    /// <summary>
    /// 單位描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 單位簡稱
    /// </summary>
    public string? DeptAbbr { get; set; }

    /// <summary>
    /// 單位類別(一級單位=10/二級單位=20/其他單位=30)
    /// </summary>
    public int? DeptType { get; set; }

    /// <summary>
    /// 所屬職系
    /// </summary>
    public int? DeptContentId { get; set; }

    /// <summary>
    /// 職掌
    /// </summary>
    public string? Duties { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 合併的主單位
    /// </summary>
    public int? MergedDeptId { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual ICollection<BonusExcludeDept> BonusExcludeDepts { get; set; } = new List<BonusExcludeDept>();

    public virtual ICollection<BonusRate> BonusRates { get; set; } = new List<BonusRate>();

    public virtual ICollection<BonusTypeDetail> BonusTypeDetails { get; set; } = new List<BonusTypeDetail>();

    public virtual ICollection<CasualForm> CasualForms { get; set; } = new List<CasualForm>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyInsure> CompanyInsures { get; set; } = new List<CompanyInsure>();

    public virtual ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();

    public virtual ICollection<DeptChange> DeptChangeDepts { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptChange> DeptChangeMergedDepts { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptChange> DeptChangeNewParentDepts { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptChange> DeptChangeParentDepts { get; set; } = new List<DeptChange>();

    public virtual DeptContent? DeptContent { get; set; }

    public virtual ICollection<DeptJob> DeptJobs { get; set; } = new List<DeptJob>();

    public virtual ICollection<DeptManning> DeptMannings { get; set; } = new List<DeptManning>();

    public virtual ICollection<DutyMonthResult> DutyMonthResults { get; set; } = new List<DutyMonthResult>();

    public virtual ICollection<DutyResult> DutyResults { get; set; } = new List<DutyResult>();

    public virtual ICollection<EmpBonu> EmpBonus { get; set; } = new List<EmpBonu>();

    public virtual ICollection<EmpDataWork> EmpDataWorkDepts { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDataWork> EmpDataWorkSalaryReportDepts { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDatum> EmpDatumDepts { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDatum> EmpDatumSalaryReportDepts { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpJobExp> EmpJobExps { get; set; } = new List<EmpJobExp>();

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelays { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertime> EmpOvertimes { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpProjectCostDetail> EmpProjectCostDetails { get; set; } = new List<EmpProjectCostDetail>();

    public virtual ICollection<EmpReporting> EmpReportingDepts { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpReporting> EmpReportingSalaryReportDepts { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<HeadCount> HeadCounts { get; set; } = new List<HeadCount>();

    public virtual ICollection<Dept> InverseMergedDept { get; set; } = new List<Dept>();

    public virtual ICollection<Dept> InverseParentDept { get; set; } = new List<Dept>();

    public virtual EmpDatum? ManagerEmpData { get; set; }

    public virtual Dept? MergedDept { get; set; }

    public virtual Dept? ParentDept { get; set; }

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<SalaryAcctsPtge> SalaryAcctsPtges { get; set; } = new List<SalaryAcctsPtge>();

    public virtual ICollection<SalaryAcctsTran> SalaryAcctsTrans { get; set; } = new List<SalaryAcctsTran>();

    public virtual ICollection<SalaryDatum> SalaryDatumDepts { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<SalaryDatum> SalaryDatumRealDepts { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
