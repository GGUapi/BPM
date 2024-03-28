using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class JobFunction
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
    /// 職務名稱
    /// </summary>
    public string Name { get; set; } = null!;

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

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DeptJob> DeptJobs { get; set; } = new List<DeptJob>();

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpReporting> EmpReportings { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; set; } = new List<SalaryAllowance>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
