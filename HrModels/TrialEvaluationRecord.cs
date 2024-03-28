using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TrialEvaluationRecord
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 評核類別(10=一般人員/20=主管)
    /// </summary>
    public int TrialEvaluationType { get; set; }

    /// <summary>
    /// 評核狀態(10=未寄送/20=通知承辦人/30=評核中/40=已評核)
    /// </summary>
    public int TrialStatus { get; set; }

    /// <summary>
    /// 評核結果(1=試用合格/2=延長試用/3=不合格/4=尚未評核)
    /// </summary>
    public int TrialResult { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 職稱識別碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 到職日
    /// </summary>
    public DateTime AssumeDate { get; set; }

    /// <summary>
    /// 試用期滿日
    /// </summary>
    public DateTime TrailDate { get; set; }

    /// <summary>
    /// 延長期滿日(評核結果延長試用)
    /// </summary>
    public DateTime? ExtendDate { get; set; }

    /// <summary>
    /// 預計離職日(評核結果不合格)
    /// </summary>
    public DateTime? ExpectedDate { get; set; }

    /// <summary>
    /// 單位輔導人員識別碼(ESS)
    /// </summary>
    public int? CounselorEmpDataId { get; set; }

    /// <summary>
    /// 事假(時)(ESS)
    /// </summary>
    public decimal? PersonalLeave { get; set; }

    /// <summary>
    /// 病假(時)(ESS)
    /// </summary>
    public decimal? SickLeave { get; set; }

    /// <summary>
    /// 遲到早退次數(ESS)
    /// </summary>
    public int? LateLe { get; set; }

    /// <summary>
    /// 曠職時數(ESS)
    /// </summary>
    public decimal? Awl { get; set; }

    /// <summary>
    /// 期滿分數(ESS)
    /// </summary>
    public int? TotalScore { get; set; }

    /// <summary>
    /// 寄送通知日期
    /// </summary>
    public DateTime? NotifyDate { get; set; }

    /// <summary>
    /// 寄送通知識別UID
    /// </summary>
    public Guid? NotifyUid { get; set; }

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

    public virtual EmpDatum? CounselorEmpData { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual TrialEvaluationSet TrialEvaluationSet { get; set; } = null!;
}
