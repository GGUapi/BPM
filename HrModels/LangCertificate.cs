using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LangCertificate
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 語言證照類別識別碼
    /// </summary>
    public int LangCertificateGroupId { get; set; }

    /// <summary>
    /// 語言證照代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 語言證照名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 計分(-99.99~99.99)
    /// </summary>
    public decimal? PmScore { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpLangCertificate> EmpLangCertificates { get; set; } = new List<EmpLangCertificate>();

    public virtual LangCertificateGroup LangCertificateGroup { get; set; } = null!;
}
