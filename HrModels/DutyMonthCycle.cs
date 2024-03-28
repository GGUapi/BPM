using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyMonthCycle
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 固定時數
    /// </summary>
    public double? StandardHours { get; set; }

    /// <summary>
    /// 已付款註記
    /// </summary>
    public bool PayFlag { get; set; }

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
    /// 建立人員
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum? EmpData { get; set; }

    public virtual User? UpdateUser { get; set; }
}
