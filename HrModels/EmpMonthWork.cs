using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpMonthWork
{
    public int Id { get; set; }

    /// <summary>
    /// 工作年月
    /// </summary>
    public string WorkMonth { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double WorkHours { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// 
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
