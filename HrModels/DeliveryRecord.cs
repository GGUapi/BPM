using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryRecord
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 送件日期
    /// </summary>
    public DateTime? DeliveryDate { get; set; }

    /// <summary>
    /// 送件對象
    /// </summary>
    public string? DeliveryObject { get; set; }

    /// <summary>
    /// 送件回覆
    /// </summary>
    public string? DeliveryReply { get; set; }

    /// <summary>
    /// 回覆日期
    /// </summary>
    public DateTime? ReplyDate { get; set; }

    /// <summary>
    /// 說明
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 派駐日期起
    /// </summary>
    public DateTime? ExpatriateBegin { get; set; }

    /// <summary>
    /// 派駐日期迄
    /// </summary>
    public DateTime? ExpatriateEnd { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
