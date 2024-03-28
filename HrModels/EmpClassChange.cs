using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpClassChange
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 調班方式(1:班別互調/2:作息互調)
    /// </summary>
    public string? ClassChangeType { get; set; }

    /// <summary>
    /// 調班前開始時間
    /// </summary>
    public DateTime BeginTimeBefore { get; set; }

    /// <summary>
    /// 調班前結束時間
    /// </summary>
    public DateTime EndTimeBefor { get; set; }

    /// <summary>
    /// 調班後開始時間
    /// </summary>
    public DateTime BeginTimeAfter { get; set; }

    /// <summary>
    /// 調班後結束時間
    /// </summary>
    public DateTime EndTimeAfter { get; set; }

    /// <summary>
    /// 調班前班別代碼
    /// </summary>
    public int? ClassBeforeId { get; set; }

    /// <summary>
    /// 調班後班別代碼
    /// </summary>
    public int? ClassAfterId { get; set; }

    /// <summary>
    /// 核准
    /// </summary>
    public bool Approved { get; set; }

    public virtual Class? ClassAfter { get; set; }

    public virtual Class? ClassBefore { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
