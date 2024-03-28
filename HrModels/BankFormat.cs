using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BankFormat
{
    public int Id { get; set; }

    /// <summary>
    /// 銀行代碼
    /// </summary>
    public int BankId { get; set; }

    /// <summary>
    /// 格式名稱
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 啟用/停用
    /// </summary>
    public bool? Enabled { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 銀行轉帳格式資料項目(1:首筆/2:資料明細/3:尾筆)
    /// </summary>
    public string? BankFormatType { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual ICollection<BankFormatDetail> BankFormatDetails { get; set; } = new List<BankFormatDetail>();
}
