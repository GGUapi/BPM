using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Grade
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 職等代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 職等名稱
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
    /// 職等級數
    /// </summary>
    public int GradeLevel { get; set; }

    /// <summary>
    /// 官等(委任=1/薦任=2/簡任=3)
    /// </summary>
    public int? OfficialRank { get; set; }

    /// <summary>
    /// 市場最高薪資
    /// </summary>
    public int MarketMax { get; set; }

    /// <summary>
    /// 市場最低薪資
    /// </summary>
    public int MarketLow { get; set; }

    /// <summary>
    /// 市場平均薪資
    /// </summary>
    public int MarketAvg { get; set; }

    /// <summary>
    /// 公司最高薪資
    /// </summary>
    public int CompanyMax { get; set; }

    /// <summary>
    /// 公司最低薪資
    /// </summary>
    public int CompanyLow { get; set; }

    /// <summary>
    /// 公司平均薪資
    /// </summary>
    public int CompanyAvg { get; set; }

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

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpReporting> EmpReportings { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<JobTitle> JobTitleGradeEnds { get; set; } = new List<JobTitle>();

    public virtual ICollection<JobTitle> JobTitleGradeStarts { get; set; } = new List<JobTitle>();

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; set; } = new List<SalaryAllowance>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();
}
