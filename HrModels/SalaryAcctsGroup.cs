using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryAcctsGroup
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// DR/CR
    /// </summary>
    public string Drcr { get; set; } = null!;

    /// <summary>
    /// 會計科目
    /// </summary>
    public string Glaccount { get; set; } = null!;

    /// <summary>
    /// 會計科目名稱
    /// </summary>
    public string Glname { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<SalaryAcctsGroupDetail> SalaryAcctsGroupDetails { get; set; } = new List<SalaryAcctsGroupDetail>();

    public virtual ICollection<SalaryAcctsPtge> SalaryAcctsPtges { get; set; } = new List<SalaryAcctsPtge>();

    public virtual ICollection<SalaryAcctsTran> SalaryAcctsTrans { get; set; } = new List<SalaryAcctsTran>();
}
