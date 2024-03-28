using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpLangCertificate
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
    /// 語言證照識別碼
    /// </summary>
    public int LangCertificateId { get; set; }

    /// <summary>
    /// 證照號碼
    /// </summary>
    public string? CertificateNo { get; set; }

    /// <summary>
    /// 發照單位
    /// </summary>
    public string? CertificateUnit { get; set; }

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual LangCertificate LangCertificate { get; set; } = null!;
}
