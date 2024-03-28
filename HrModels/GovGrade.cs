using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

/// <summary>
/// 官職等標準檔
/// </summary>
public partial class GovGrade
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 官職等代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 官職等名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 官等(委任=1/薦任=2/簡任=3/士(生)級=4)
    /// </summary>
    public int OfficialRank { get; set; }

    /// <summary>
    /// 公司別識別碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();
}
