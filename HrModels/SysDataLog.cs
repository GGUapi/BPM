using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SysDataLog
{
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int? CompanyId { get; set; }

    /// <summary>
    /// 使用者代碼
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// 資料表名稱
    /// </summary>
    public string TableName { get; set; } = null!;

    /// <summary>
    /// 交易類別
    /// </summary>
    public string TransType { get; set; } = null!;

    /// <summary>
    /// Controller
    /// </summary>
    public string Controller { get; set; } = null!;

    /// <summary>
    /// Action
    /// </summary>
    public string Action { get; set; } = null!;

    /// <summary>
    /// 異動前資料
    /// </summary>
    public string? DataBefore { get; set; }

    /// <summary>
    /// 異動後資料
    /// </summary>
    public string? DataAfter { get; set; }

    /// <summary>
    /// 交易時間
    /// </summary>
    public DateTime TransDate { get; set; }

    /// <summary>
    /// 使用者IP
    /// </summary>
    public string LoginIp { get; set; } = null!;

    /// <summary>
    /// 交易成功/失敗
    /// </summary>
    public bool TransSuccess { get; set; }

    /// <summary>
    /// 錯誤訊息
    /// </summary>
    public string? ErrorMsg { get; set; }
}
