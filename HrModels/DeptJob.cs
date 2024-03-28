using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeptJob
{
    /// <summary>
    /// 單位識別碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 職稱識別碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 職務識別碼
    /// </summary>
    public int JobFunctionId { get; set; }

    /// <summary>
    /// 分配人數
    /// </summary>
    public int? Allocation { get; set; }

    /// <summary>
    /// 訓練與認證
    /// </summary>
    public string? TranningCertified { get; set; }

    /// <summary>
    /// 其他發展建議
    /// </summary>
    public string? Suggestion { get; set; }

    /// <summary>
    /// 工作職掌
    /// </summary>
    public string? JobDutie { get; set; }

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

    public virtual Dept Dept { get; set; } = null!;

    public virtual ICollection<DeptJobCompetency> DeptJobCompetencies { get; set; } = new List<DeptJobCompetency>();

    public virtual ICollection<DeptJobDutyOfEmployee> DeptJobDutyOfEmployees { get; set; } = new List<DeptJobDutyOfEmployee>();

    public virtual ICollection<DeptJobKnowledgeSkill> DeptJobKnowledgeSkills { get; set; } = new List<DeptJobKnowledgeSkill>();

    public virtual ICollection<DeptJobRequire> DeptJobRequires { get; set; } = new List<DeptJobRequire>();

    public virtual JobFunction JobFunction { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;
}
