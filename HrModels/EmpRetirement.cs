using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpRetirement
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
    /// 公司提撥率
    /// </summary>
    public double? CompanyRate { get; set; }

    /// <summary>
    /// 個人提撥率
    /// </summary>
    public double? PersonalRate { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double InsureMoney { get; set; }

    /// <summary>
    /// 狀態
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 身份別1:強制提繳/2:自願提繳/3:雇主自願提繳
    /// </summary>
    public string? IdentityType { get; set; }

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

    public virtual User? UpdateUser { get; set; }
}
