using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Project
{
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
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 專案負責人
    /// </summary>
    public int? ProjectEmpDataId { get; set; }

    /// <summary>
    /// 啟用與否
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別ID
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpProjectCostDetail> EmpProjectCostDetails { get; set; } = new List<EmpProjectCostDetail>();

    public virtual ICollection<EmpProject> EmpProjects { get; set; } = new List<EmpProject>();

    public virtual EmpDatum? ProjectEmpData { get; set; }
}
