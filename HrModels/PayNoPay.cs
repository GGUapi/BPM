using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PayNoPay
{
    public int Id { get; set; }

    /// <summary>
    /// 發薪批號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 薪資類別代碼
    /// </summary>
    public int SalaryTypeId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual SalaryType SalaryType { get; set; } = null!;
}
