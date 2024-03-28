using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpCareer
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 公司名稱
    /// </summary>
    public string? CompanyName { get; set; }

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
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
