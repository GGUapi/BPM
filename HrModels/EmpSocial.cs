using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSocial
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 社會保障證號
    /// </summary>
    public string? SocialSecurityNo { get; set; }

    /// <summary>
    /// 養老保險手冊編號
    /// </summary>
    public string? PensionInsuranceNo { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
