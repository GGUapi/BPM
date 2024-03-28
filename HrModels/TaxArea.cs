using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class TaxArea
{
    public int Id { get; set; }

    /// <summary>
    /// 統一編號
    /// </summary>
    public string UnifiedNo { get; set; } = null!;

    /// <summary>
    /// 稅籍編號
    /// </summary>
    public string TaxNo { get; set; } = null!;

    /// <summary>
    /// 縣市代碼
    /// </summary>
    public string CityCode { get; set; } = null!;

    /// <summary>
    /// 總分處代號
    /// </summary>
    public string? DivId { get; set; }

    /// <summary>
    /// 媒體單位代號
    /// </summary>
    public string? MediaId { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string TaxAddress { get; set; } = null!;

    /// <summary>
    /// 所別
    /// </summary>
    public string? OfficeCode { get; set; }

    /// <summary>
    /// 稽徵機關代碼
    /// </summary>
    public string TaxAuthId { get; set; } = null!;

    /// <summary>
    /// 房屋稅籍編號
    /// </summary>
    public string? HousingTaxId { get; set; }

    /// <summary>
    /// 扣繳義務人
    /// </summary>
    public string WithholdingAgent { get; set; } = null!;

    /// <summary>
    /// 稽徵機關名稱
    /// </summary>
    public string? TaxAuthName { get; set; }

    /// <summary>
    /// 公司名稱
    /// </summary>
    public string CompanyName { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public string ContactPerson { get; set; } = null!;

    public string ContactTel { get; set; } = null!;

    public string? ContactEmail { get; set; }

    public bool ListedCompany { get; set; }

    public string? FinInsNote { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjusts { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxDeal> IncomeTaxDeals { get; set; } = new List<IncomeTaxDeal>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPeople { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxSum> IncomeTaxSums { get; set; } = new List<IncomeTaxSum>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<WelfareTaxCycle> WelfareTaxCycles { get; set; } = new List<WelfareTaxCycle>();

    public virtual ICollection<WelfareTaxDeal> WelfareTaxDeals { get; set; } = new List<WelfareTaxDeal>();

    public virtual ICollection<WelfareTaxSum> WelfareTaxSums { get; set; } = new List<WelfareTaxSum>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTrans { get; set; } = new List<WelfareTaxTran>();
}
