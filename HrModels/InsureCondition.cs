using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class InsureCondition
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
    /// 投保條件名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 減免比率
    /// </summary>
    public double? FeeReduce { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 補助上限金額
    /// </summary>
    public double? AmountMax { get; set; }

    /// <summary>
    /// 投保類別
    /// </summary>
    public string InsureType { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpHealthMember> EmpHealthMembers { get; set; } = new List<EmpHealthMember>();

    public virtual ICollection<EmpHealth> EmpHealths { get; set; } = new List<EmpHealth>();

    public virtual ICollection<EmpLabor> EmpLabors { get; set; } = new List<EmpLabor>();
}
