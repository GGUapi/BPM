using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpWriteOffAbsent
{
    public int Id { get; set; }

    /// <summary>
    /// 沖銷批號
    /// </summary>
    public string WriteOffFormNo { get; set; } = null!;

    public DateTime WriteOffEndDate { get; set; }

    /// <summary>
    /// 沖銷日期
    /// </summary>
    public DateTime RecognizedDate { get; set; }

    /// <summary>
    /// 沖銷假別
    /// </summary>
    public int WriteOffAbsentId { get; set; }

    /// <summary>
    /// 沖銷假別的最小計算數
    /// </summary>
    public double? MinNumber { get; set; }

    /// <summary>
    /// 計算單位數
    /// </summary>
    public int? CalculatedNumber { get; set; }

    /// <summary>
    /// 單位
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    public int CompanyId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual ICollection<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetails { get; set; } = new List<EmpWriteOffAbsentDetail>();

    public virtual User? UpdateUser { get; set; }

    public virtual Absent WriteOffAbsent { get; set; } = null!;
}
