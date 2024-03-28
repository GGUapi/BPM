using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxDeal
{
    public int Id { get; set; }

    public string Idnumber { get; set; } = null!;

    public int TaxAreaId { get; set; }

    public DateTime PayDate { get; set; }

    public double TaxableIncome { get; set; }

    public int IncomeTaxTypeId { get; set; }

    public int? CareerTypeId { get; set; }

    public double IncomeTax { get; set; }

    public double PayAmount { get; set; }

    public double TaxRate { get; set; }

    public string IncomeYear { get; set; } = null!;

    public string IncomeYearMonth { get; set; } = null!;

    public string? SalaryFormNo { get; set; }

    public int CompanyId { get; set; }

    public bool LockFlag { get; set; }

    public string? TaxFormNo { get; set; }

    public double RetireAmount { get; set; }

    /// <summary>
    /// 自定欄位(所得格式為51，房屋稅藉編碼)
    /// </summary>
    public string? UserDef { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreateUserId { get; set; }

    public virtual CareerType? CareerType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual IncomeTaxType IncomeTaxType { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;
}
