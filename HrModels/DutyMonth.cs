using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyMonth
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 月工時名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 加班費(時薪)
    /// </summary>
    public int Otsalary { get; set; }

    /// <summary>
    /// 有薪假(時薪)
    /// </summary>
    public int Absalary { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpDutyCard> EmpDutyCards { get; set; } = new List<EmpDutyCard>();
}
