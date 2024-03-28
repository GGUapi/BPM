using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ScheduleUploadLog
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 班表年月
    /// </summary>
    public string? ScheduleYearMonth { get; set; }

    /// <summary>
    /// 班表上傳說明
    /// </summary>
    public string? ScheduleUploadDesc { get; set; }

    /// <summary>
    /// 班表上傳錯誤說明
    /// </summary>
    public string? ScheduleUploadErrorDesc { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual User? CreateUser { get; set; }

    public virtual EmpDatum? EmpData { get; set; }
}
