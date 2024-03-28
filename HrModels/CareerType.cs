using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CareerType
{
    public int Id { get; set; }

    /// <summary>
    /// 業務類別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 業務類別名稱
    /// </summary>
    public string Name { get; set; } = null!;

    public virtual ICollection<IncomeTaxDeal> IncomeTaxDeals { get; set; } = new List<IncomeTaxDeal>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPeople { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxSum> IncomeTaxSums { get; set; } = new List<IncomeTaxSum>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();
}
