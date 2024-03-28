using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDataPhotoTemp
{
    /// <summary>
    /// Guid
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 圖片
    /// </summary>
    public byte[] PhotoImage { get; set; } = null!;

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }
}
