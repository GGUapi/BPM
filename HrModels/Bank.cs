using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Bank
{
    /// <summary>
    /// 幣別代碼
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 銀行代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 銀行名稱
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
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 轉檔名稱
    /// </summary>
    public string TransferFileName { get; set; } = null!;

    /// <summary>
    /// 幣別代碼
    /// </summary>
    public int CurrencyId { get; set; }

    public virtual ICollection<BankFormat> BankFormats { get; set; } = new List<BankFormat>();

    public virtual Company Company { get; set; } = null!;

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<EmpBank> EmpBanks { get; set; } = new List<EmpBank>();

    public virtual ICollection<EmpTransfer> EmpTransfers { get; set; } = new List<EmpTransfer>();

    public virtual ICollection<TransferBank> TransferBanks { get; set; } = new List<TransferBank>();
}
