using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BonusType
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 雇用別
    /// </summary>
    public int HireId { get; set; }

    /// <summary>
    /// 加碼數
    /// </summary>
    public double Overweight { get; set; }

    /// <summary>
    /// 固定指標
    /// </summary>
    public bool FixedIndex { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual ICollection<BonusTypeDetail> BonusTypeDetails { get; set; } = new List<BonusTypeDetail>();

    public virtual Company Company { get; set; } = null!;

    public virtual Hire Hire { get; set; } = null!;
}
