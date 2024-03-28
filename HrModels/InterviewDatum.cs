using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class InterviewDatum
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 面試日期
    /// </summary>
    public DateTime InterviewDate { get; set; }

    /// <summary>
    /// 面試結果
    /// </summary>
    public int? InterviewResultsId { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// 面試官
    /// </summary>
    public int? Interviewer { get; set; }

    /// <summary>
    /// 結果通知日期
    /// </summary>
    public DateTime? NoticeDate { get; set; }

    /// <summary>
    /// 通知內容
    /// </summary>
    public string? Notice { get; set; }

    /// <summary>
    /// 預計可上班日
    /// </summary>
    public DateTime? ExpectedDate { get; set; }

    /// <summary>
    /// 期望待遇
    /// </summary>
    public double? ExpectedSalary { get; set; }

    /// <summary>
    /// 送件紀錄ID
    /// </summary>
    public int? DeliveryDataId { get; set; }

    public virtual DeliveryDatum? DeliveryData { get; set; }

    public virtual ErmOption? InterviewResults { get; set; }

    public virtual EmpDatum? InterviewerNavigation { get; set; }

    public virtual RecruitDatum RecruitData { get; set; } = null!;
}
