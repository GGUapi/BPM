using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpEducation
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
    /// 教育程度代碼
    /// </summary>
    public int EducationId { get; set; }

    /// <summary>
    /// 學校名稱
    /// </summary>
    public string? SchoolName { get; set; }

    /// <summary>
    /// 科系名稱
    /// </summary>
    public int? SchoolDeptId { get; set; }

    /// <summary>
    /// 科系名稱
    /// </summary>
    public string? DeptDescription { get; set; }

    /// <summary>
    /// 起始年月
    /// </summary>
    public string? BeginYearMonth { get; set; }

    /// <summary>
    /// 結束年月
    /// </summary>
    public string? EndYearMonth { get; set; }

    /// <summary>
    /// 取得學位
    /// </summary>
    public bool Degree { get; set; }

    /// <summary>
    /// 最高學歷
    /// </summary>
    public bool TopEducation { get; set; }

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

    public virtual Education Education { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual SchoolDept? SchoolDept { get; set; }
}
