using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Competency
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 職能代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 職能名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 職能職組識別碼
    /// </summary>
    public int CompetencyGroupId { get; set; }

    /// <summary>
    /// 職能層級識別碼
    /// </summary>
    public int CompetencyLevelId { get; set; }

    /// <summary>
    /// 職能定義
    /// </summary>
    public string? CompetencyDesc { get; set; }

    /// <summary>
    /// 行為指標
    /// </summary>
    public string? BehaviorIndicator { get; set; }

    /// <summary>
    /// 發展計畫
    /// </summary>
    public string? DevelopmentPlan { get; set; }

    /// <summary>
    /// 其他發展
    /// </summary>
    public string? DevelopmentOther { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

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

    public virtual CompetencyGroup CompetencyGroup { get; set; } = null!;

    public virtual CompetencyLevel CompetencyLevel { get; set; } = null!;

    public virtual ICollection<DeptJobCompetency> DeptJobCompetencies { get; set; } = new List<DeptJobCompetency>();
}
