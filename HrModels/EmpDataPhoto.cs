using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDataPhoto
{
    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// Guid
    /// </summary>
    public Guid PhotoId { get; set; }

    /// <summary>
    /// 圖片
    /// </summary>
    public byte[] PhotoImage { get; set; } = null!;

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

    public virtual EmpDatum EmpData { get; set; } = null!;
}
