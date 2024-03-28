using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpBank
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 順序
    /// </summary>
    public int? EmpBankOrder { get; set; }

    /// <summary>
    /// 銀行識別碼
    /// </summary>
    public int BankId { get; set; }

    /// <summary>
    /// 銀行代碼
    /// </summary>
    public string? BranchFisc { get; set; }

    /// <summary>
    /// 分行碼
    /// </summary>
    public string? BranchNo { get; set; }

    /// <summary>
    /// 帳號
    /// </summary>
    public string? Account { get; set; }

    /// <summary>
    /// 帳戶名稱
    /// </summary>
    public string? AccountName { get; set; }

    /// <summary>
    /// 轉帳方式(1:按金額發放/2:按比率發放)
    /// </summary>
    public string? TransferType { get; set; }

    /// <summary>
    /// 轉帳金額上限
    /// </summary>
    public int? LimitAmount { get; set; }

    /// <summary>
    /// 轉帳比率
    /// </summary>
    public int? TransferPercent { get; set; }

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

    public virtual Bank Bank { get; set; } = null!;

    public virtual EmpDatum? EmpData { get; set; }
}
