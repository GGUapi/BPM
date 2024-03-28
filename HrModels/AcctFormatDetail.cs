using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class AcctFormatDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 分錄檔案轉出格式主檔代碼
    /// </summary>
    public int AcctFormatId { get; set; }

    /// <summary>
    /// 分錄檔案轉出格式資料項目
    /// </summary>
    public int SysParametersId { get; set; }

    /// <summary>
    /// 固定值
    /// </summary>
    public string? FixValue { get; set; }

    /// <summary>
    /// 位置(起)
    /// </summary>
    public int BeginLoc { get; set; }

    /// <summary>
    /// 位置(迄)
    /// </summary>
    public int EndLoc { get; set; }

    /// <summary>
    /// 靠左對齊(true:靠左/false:靠右)
    /// </summary>
    public bool? AlignLeft { get; set; }

    /// <summary>
    /// 1:不足資料補0/2:不足資料補空白
    /// </summary>
    public string? FullValue { get; set; }

    /// <summary>
    /// 啟用/停用
    /// </summary>
    public bool Enabled { get; set; }

    public virtual AcctFormat AcctFormat { get; set; } = null!;

    public virtual SysParameter SysParameters { get; set; } = null!;
}
