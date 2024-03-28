using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TransferBank
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 銀行代碼
    /// </summary>
    public int? BankId { get; set; }

    /// <summary>
    /// 總金額
    /// </summary>
    public double TotalAmount { get; set; }

    /// <summary>
    /// 轉出磁片註記
    /// </summary>
    public bool? DiskFlag { get; set; }

    /// <summary>
    /// 報表註記
    /// </summary>
    public bool? ReportFlag { get; set; }

    /// <summary>
    /// 轉帳日期
    /// </summary>
    public DateTime? TransferDate { get; set; }

    /// <summary>
    /// 薪資類別代碼
    /// </summary>
    public int? SalaryTypeId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Bank? Bank { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual SalaryType? SalaryType { get; set; }
}
