using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Hire
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 雇用別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 雇用別名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別識別碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual ICollection<BonusType> BonusTypes { get; set; } = new List<BonusType>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpBonu> EmpBonus { get; set; } = new List<EmpBonu>();

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpReporting> EmpReportings { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<HeadCount> HeadCounts { get; set; } = new List<HeadCount>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();
}
