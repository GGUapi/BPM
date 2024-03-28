using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryItemGroup
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資項目類別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 薪資項目類別職稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<PayItem> PayItems { get; set; } = new List<PayItem>();

    public virtual ICollection<SalaryItem> SalaryItems { get; set; } = new List<SalaryItem>();
}
