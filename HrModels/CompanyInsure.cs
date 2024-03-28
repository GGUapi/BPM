using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CompanyInsure
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int? SalaryItemId { get; set; }

    /// <summary>
    /// 金額
    /// </summary>
    public double Amount { get; set; }

    public double? InsureMoney { get; set; }

    /// <summary>
    /// 員工別代碼
    /// </summary>
    public int? Dlidl { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int? CostId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Cost? Cost { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual SalaryItem? SalaryItem { get; set; }
}
