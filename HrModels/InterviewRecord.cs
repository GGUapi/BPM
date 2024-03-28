using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class InterviewRecord
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 面試日期
    /// </summary>
    public DateTime InterviewDate { get; set; }

    /// <summary>
    /// 面試結果
    /// </summary>
    public string? InterviewResults { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// 面試官
    /// </summary>
    public string? Interviewer { get; set; }

    /// <summary>
    /// 結果通知日期
    /// </summary>
    public DateTime? NoticeDate { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
