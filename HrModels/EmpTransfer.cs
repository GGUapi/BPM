using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpTransfer
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 銀行代碼
    /// </summary>
    public int? BankId { get; set; }

    /// <summary>
    /// 轉帳戶名
    /// </summary>
    public string? TransferName { get; set; }

    /// <summary>
    /// 轉帳帳號
    /// </summary>
    public string? TransferAccount { get; set; }

    /// <summary>
    /// 轉帳金額
    /// </summary>
    public double? TransferMoney { get; set; }

    public DateTime? TransferDate { get; set; }

    /// <summary>
    /// 分行碼
    /// </summary>
    public string? BranchNo { get; set; }

    /// <summary>
    /// 薪資類別
    /// </summary>
    public int? SalaryTypeId { get; set; }

    public virtual Bank? Bank { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual SalaryType? SalaryType { get; set; }
}
