using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitSkill
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 專業技能代碼
    /// </summary>
    public int SkillId { get; set; }

    /// <summary>
    /// 熟練程度
    /// </summary>
    public int SkillLevelId { get; set; }

    public virtual RecruitDatum RecruitData { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;

    public virtual ErmOption SkillLevel { get; set; } = null!;
}
