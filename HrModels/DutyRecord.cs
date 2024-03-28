using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyRecord
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 刷進時間
    /// </summary>
    public DateTime? InTime { get; set; }

    /// <summary>
    /// 刷出時間
    /// </summary>
    public DateTime? OutTime { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string CardNo { get; set; } = null!;

    /// <summary>
    /// 原因
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? Flag { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
