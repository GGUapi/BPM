using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitCareer
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 公司名稱
    /// </summary>
    public string CompanyName { get; set; } = null!;

    /// <summary>
    /// 部門名稱
    /// </summary>
    public string? DeptName { get; set; }

    /// <summary>
    /// 職務名稱
    /// </summary>
    public string? JobFunction { get; set; }

    /// <summary>
    /// 工作內容
    /// </summary>
    public string? WorkContent { get; set; }

    /// <summary>
    /// 每月薪資
    /// </summary>
    public int? MonthSalary { get; set; }

    /// <summary>
    /// 起始年月
    /// </summary>
    public string? CareerBeginYearMonth { get; set; }

    /// <summary>
    /// 結束年月
    /// </summary>
    public string? CareerEndYearMonth { get; set; }

    /// <summary>
    /// 年資
    /// </summary>
    public double? WorkingYear { get; set; }

    /// <summary>
    /// 離職原因
    /// </summary>
    public string? ResignationReason { get; set; }

    /// <summary>
    /// 有效(相關)年資
    /// </summary>
    public bool IsApprove { get; set; }
}
