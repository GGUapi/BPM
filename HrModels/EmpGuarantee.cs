using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpGuarantee
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 保證人姓名
    /// </summary>
    public string? GuaranteeName { get; set; }

    /// <summary>
    /// 保證人身份證字號
    /// </summary>
    public string? Idnumber { get; set; }

    /// <summary>
    /// 保證人生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 保證人電話
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 保證人手機
    /// </summary>
    public string? Mobile { get; set; }

    /// <summary>
    /// 保證人地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 對保日期
    /// </summary>
    public DateTime? EnsureDate { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public string Type { get; set; } = null!;

    public string? Remark { get; set; }

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
