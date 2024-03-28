using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpWriteOffAbsentDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 沖銷主檔編號
    /// </summary>
    public int EmpWriteOffAbsentId { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 員工預支假單編號
    /// </summary>
    public int OverdraftEmpAbsentId { get; set; }

    /// <summary>
    /// 員工沖銷假單編號
    /// </summary>
    public int? OverdraftEmpWorkAdjustId { get; set; }

    /// <summary>
    /// 沖銷員工追補假檔編號
    /// </summary>
    public int? WritenOffEmpWorkAdjustId { get; set; }

    /// <summary>
    /// 預支時數
    /// </summary>
    public double? OverdraftAmount { get; set; }

    /// <summary>
    /// 沖銷時數
    /// </summary>
    public double? WritenOffAmount { get; set; }

    /// <summary>
    /// 未沖銷預支假時數
    /// </summary>
    public double? LaveAmount { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpWriteOffAbsent EmpWriteOffAbsent { get; set; } = null!;

    public virtual EmpAbsent OverdraftEmpAbsent { get; set; } = null!;

    public virtual EmpWorkAdjust? OverdraftEmpWorkAdjust { get; set; }

    public virtual EmpWorkAdjust? WritenOffEmpWorkAdjust { get; set; }
}
