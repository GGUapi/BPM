using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDoor
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 卡別
    /// </summary>
    public string? CardType { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string CardNo { get; set; } = null!;

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// 備註一
    /// </summary>
    public string? Memo1 { get; set; }

    /// <summary>
    /// 備註二
    /// </summary>
    public string? Memo2 { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
