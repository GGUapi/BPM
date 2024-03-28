using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpLicense
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 證照種類識別碼
    /// </summary>
    public int? LicenseTypeId { get; set; }

    /// <summary>
    /// 證照名稱
    /// </summary>
    public string? LicenseName { get; set; }

    /// <summary>
    /// 證照號碼
    /// </summary>
    public string? LicensenNo { get; set; }

    /// <summary>
    /// 發照單位
    /// </summary>
    public string? LicensingUnit { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 年度
    /// </summary>
    public int? Year { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Memo { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual LicenseType? LicenseType { get; set; }
}
