using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ErmOption
{
    public int Id { get; set; }

    /// <summary>
    /// 招募代碼群組
    /// </summary>
    public int ErmOptionGroupId { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 資料更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 資料更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 資料建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 資料建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual ICollection<DeliveryDatum> DeliveryData { get; set; } = new List<DeliveryDatum>();

    public virtual ErmOptionGroup ErmOptionGroup { get; set; } = null!;

    public virtual ICollection<InterviewDatum> InterviewData { get; set; } = new List<InterviewDatum>();

    public virtual ICollection<RecruitDatum> RecruitDatumRecruitOperations { get; set; } = new List<RecruitDatum>();

    public virtual ICollection<RecruitDatum> RecruitDatumRecruitStatuses { get; set; } = new List<RecruitDatum>();

    public virtual ICollection<RecruitJob> RecruitJobDeliveryTypes { get; set; } = new List<RecruitJob>();

    public virtual ICollection<RecruitJob> RecruitJobPaymentTypes { get; set; } = new List<RecruitJob>();

    public virtual ICollection<RecruitJob> RecruitJobStatuses { get; set; } = new List<RecruitJob>();

    public virtual ICollection<RecruitSkill> RecruitSkills { get; set; } = new List<RecruitSkill>();
}
