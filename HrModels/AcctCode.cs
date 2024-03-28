using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class AcctCode
{
    public int Id { get; set; }

    /// <summary>
    /// 分錄代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 分錄名稱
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
    /// 公司銀行帳號
    /// </summary>
    public string? CompanyAcct { get; set; }

    /// <summary>
    /// 轉檔名稱
    /// </summary>
    public string TransferFileName { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int? CompanyId { get; set; }

    public virtual ICollection<AcctFormat> AcctFormats { get; set; } = new List<AcctFormat>();

    public virtual Company? Company { get; set; }
}
