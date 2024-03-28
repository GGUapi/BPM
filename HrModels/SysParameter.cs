using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SysParameter
{
    public int Id { get; set; }

    /// <summary>
    /// 參數類別
    /// </summary>
    public string LookupType { get; set; } = null!;

    /// <summary>
    /// 參數代碼
    /// </summary>
    public int LookupCode { get; set; }

    /// <summary>
    /// 參數說明
    /// </summary>
    public string ParameterDesc { get; set; } = null!;

    /// <summary>
    /// 啟用/停用
    /// </summary>
    public bool Enabled { get; set; }

    public virtual ICollection<AcctFormatDetail> AcctFormatDetails { get; set; } = new List<AcctFormatDetail>();

    public virtual ICollection<BankFormatDetail> BankFormatDetails { get; set; } = new List<BankFormatDetail>();
}
