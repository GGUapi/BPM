using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class InsureCompare
{
    public int Id { get; set; }

    /// <summary>
    /// 保險年月
    /// </summary>
    public string InsureYearMonth { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 保險類別
    /// </summary>
    public string InsureType { get; set; } = null!;

    /// <summary>
    /// 實際個人負擔
    /// </summary>
    public double? PrePersonalMoney { get; set; }

    /// <summary>
    /// 實際公司負擔
    /// </summary>
    public double? PreCompanyMoney { get; set; }

    /// <summary>
    /// 帳單個人負擔
    /// </summary>
    public double? BillPersonalMoney { get; set; }

    /// <summary>
    /// 帳單公司負擔
    /// </summary>
    public double? BillompanyMoney { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
