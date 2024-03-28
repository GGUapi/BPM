using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 送件紀錄ID
    /// </summary>
    public int DeliveryDataId { get; set; }

    /// <summary>
    /// 送件追蹤日期
    /// </summary>
    public DateTime DescDate { get; set; }

    /// <summary>
    /// 說明
    /// </summary>
    public string Description { get; set; } = null!;

    public virtual DeliveryDatum DeliveryData { get; set; } = null!;
}
