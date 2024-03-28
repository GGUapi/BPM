using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TrialEvaluationSet
{
    /// <summary>
    /// 評核類別(10=一般人員/20=主管)
    /// </summary>
    public int TrialEvaluationType { get; set; }

    /// <summary>
    /// 試用期滿天數
    /// </summary>
    public int TrialExpireDay { get; set; }

    /// <summary>
    /// 延長評核天數
    /// </summary>
    public int ExtendedDay { get; set; }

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

    public virtual ICollection<JobTitle> JobTitles { get; set; } = new List<JobTitle>();

    public virtual ICollection<TrialEvaluationRecord> TrialEvaluationRecords { get; set; } = new List<TrialEvaluationRecord>();
}
