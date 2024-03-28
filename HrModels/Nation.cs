using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Nation
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 國籍名稱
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

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpReporting> EmpReportings { get; set; } = new List<EmpReporting>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPeople { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<RecruitDatum> RecruitData { get; set; } = new List<RecruitDatum>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTrans { get; set; } = new List<WelfareTaxTran>();
}
