using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryCheckWork
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 原因
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 數值
    /// </summary>
    public double Amount { get; set; }

    /// <summary>
    /// 調整幅度
    /// </summary>
    public double? Balance { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 核定幣別
    /// </summary>
    public int CheckCurrencyId { get; set; }

    /// <summary>
    /// 發薪幣別
    /// </summary>
    public int PayCurrencyId { get; set; }

    public virtual Currency CheckCurrency { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual Currency PayCurrency { get; set; } = null!;

    public virtual SalaryItem SalaryItem { get; set; } = null!;
}
