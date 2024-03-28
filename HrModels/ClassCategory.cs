using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ClassCategory
{
    public int Id { get; set; }

    /// <summary>
    /// 彙總類別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 彙總類別職稱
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

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Company Company { get; set; } = null!;
}
