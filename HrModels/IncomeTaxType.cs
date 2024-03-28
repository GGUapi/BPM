using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxType
{
    public int Id { get; set; }

    public string TaxType { get; set; } = null!;

    public string TaxTypeCode { get; set; } = null!;

    public string? RemarkFlag { get; set; }

    public string? TaxDesc { get; set; }

    public string SerialCode { get; set; } = null!;

    public DateTime? UpdateDate { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreateUserId { get; set; }

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjusts { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxDeal> IncomeTaxDeals { get; set; } = new List<IncomeTaxDeal>();

    public virtual ICollection<IncomeTaxSum> IncomeTaxSums { get; set; } = new List<IncomeTaxSum>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<WelfareTaxDeal> WelfareTaxDeals { get; set; } = new List<WelfareTaxDeal>();

    public virtual ICollection<WelfareTaxSum> WelfareTaxSums { get; set; } = new List<WelfareTaxSum>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTrans { get; set; } = new List<WelfareTaxTran>();
}
