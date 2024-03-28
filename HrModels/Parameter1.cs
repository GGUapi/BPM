using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Parameter1
{
    public int Id { get; set; }

    /// <summary>
    /// 參數代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 參數名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<ParametersDetail> ParametersDetails { get; set; } = new List<ParametersDetail>();

    public virtual ICollection<ParametersFlex> ParametersFlexes { get; set; } = new List<ParametersFlex>();
}
