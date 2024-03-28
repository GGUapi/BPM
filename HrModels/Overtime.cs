using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Overtime
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 加班原因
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

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelays { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertime> EmpOvertimes { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();
}
