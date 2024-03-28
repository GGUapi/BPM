using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class HealthAdd
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼(停用)
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 個人負擔比率
    /// </summary>
    public double PersonlFeeRate { get; set; }

    /// <summary>
    /// 公司負擔比率
    /// </summary>
    public double CompanyFeeRate { get; set; }

    /// <summary>
    /// 減免投保金額倍數
    /// </summary>
    public double Multiple { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 聯絡電話
    /// </summary>
    public string? ContactTel { get; set; }

    /// <summary>
    /// 電子郵件信箱
    /// </summary>
    public string? ContactEmail { get; set; }

    /// <summary>
    /// 聯絡人姓名
    /// </summary>
    public string? ContactName { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum? EmpData { get; set; }

    public virtual User? UpdateUser { get; set; }
}
