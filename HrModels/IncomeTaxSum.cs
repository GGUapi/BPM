using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxSum
{
    /// <summary>
    /// 自動流水號(PK)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 所得稅彙總批號
    /// </summary>
    public string TaxFormNo { get; set; } = null!;

    /// <summary>
    /// 所得年度
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 應稅金額
    /// </summary>
    public double TaxableIncome { get; set; }

    /// <summary>
    /// 扣繳稅額
    /// </summary>
    public double IncomeTax { get; set; }

    /// <summary>
    /// AUT流水號起
    /// </summary>
    public string StartTransNumber { get; set; } = null!;

    /// <summary>
    /// AUT流水號迄
    /// </summary>
    public string EndTransNumber { get; set; } = null!;

    /// <summary>
    /// 份數
    /// </summary>
    public int CopiesCount { get; set; }

    /// <summary>
    /// 所得稅類別代碼
    /// </summary>
    public string TaxType { get; set; } = null!;

    /// <summary>
    /// 稅籍資料代碼
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 所得稅類別代碼
    /// </summary>
    public int IncomeTaxTypeId { get; set; }

    public int? CareerTypeId { get; set; }

    public bool? NationType { get; set; }

    /// <summary>
    /// 勞退金額
    /// </summary>
    public double RetireAmount { get; set; }

    /// <summary>
    /// 資料鎖定註記
    /// </summary>
    public bool LockFlag { get; set; }

    public virtual CareerType? CareerType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual IncomeTaxType IncomeTaxType { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;
}
