using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryUpload
{
    public int Id { get; set; }

    /// <summary>
    /// 送件紀錄ID
    /// </summary>
    public int DeliveryDataId { get; set; }

    /// <summary>
    /// 檔案名稱
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 路徑
    /// </summary>
    public string? Href { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    public virtual User? CreateUser { get; set; }

    public virtual DeliveryDatum DeliveryData { get; set; } = null!;
}
