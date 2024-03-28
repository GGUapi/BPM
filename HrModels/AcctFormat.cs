using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class AcctFormat
{
    public int Id { get; set; }

    /// <summary>
    /// 分錄檔代碼
    /// </summary>
    public int? AcctCodeId { get; set; }

    /// <summary>
    /// 格式名稱
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 啟用/停用
    /// </summary>
    public bool? Enabled { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 1:首筆/2:資料明細/3:尾筆
    /// </summary>
    public string? AcctFormatType { get; set; }

    public virtual AcctCode? AcctCode { get; set; }

    public virtual ICollection<AcctFormatDetail> AcctFormatDetails { get; set; } = new List<AcctFormatDetail>();
}
