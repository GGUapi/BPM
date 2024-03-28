using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Skill
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 專業技能名稱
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
    /// 專業技能分類
    /// </summary>
    public int? SkillGroupId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<RecruitSkill> RecruitSkills { get; set; } = new List<RecruitSkill>();

    public virtual SkillGroup? SkillGroup { get; set; }

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();
}
