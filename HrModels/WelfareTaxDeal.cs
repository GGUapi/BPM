using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class WelfareTaxDeal
{
    public int Id { get; set; }

    /// <summary>
    /// 身分證字號/統一編號
    /// </summary>
    public string Idnumber { get; set; } = null!;

    /// <summary>
    /// 稅籍資料主檔代碼
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 給付日期
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 應稅金額
    /// </summary>
    public double TaxableIncome { get; set; }

    /// <summary>
    /// 所得稅類別代碼
    /// </summary>
    public int IncomeTaxTypeId { get; set; }

    /// <summary>
    /// 扣繳稅額
    /// </summary>
    public double IncomeTax { get; set; }

    /// <summary>
    /// 給付總額
    /// </summary>
    public double PayAmount { get; set; }

    /// <summary>
    /// 扣稅率
    /// </summary>
    public double TaxRate { get; set; }

    /// <summary>
    /// 所得年月
    /// </summary>
    public string IncomeYearMonth { get; set; } = null!;

    /// <summary>
    /// 發心批號
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 資料鎖定標記
    /// </summary>
    public bool LockFlag { get; set; }

    /// <summary>
    /// 所得稅彙總批號
    /// </summary>
    public string? TaxFormNo { get; set; }

    /// <summary>
    /// 資料更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 資料更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 資料建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 資料建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual IncomeTaxType IncomeTaxType { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
