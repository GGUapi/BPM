using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RetireCompare
{
    public int Id { get; set; }

    /// <summary>
    /// 勞保投保單位代碼
    /// </summary>
    public string? LaborNo { get; set; }

    /// <summary>
    /// 檢查碼                   
    /// </summary>
    public string? CheckCode { get; set; }

    /// <summary>
    /// 計費年月
    /// </summary>
    public string? PayYearMonth { get; set; }

    /// <summary>
    /// 備註一
    /// </summary>
    public string? Mark1 { get; set; }

    /// <summary>
    /// 員工姓名
    /// </summary>
    public string? EmpName { get; set; }

    /// <summary>
    /// 備註二
    /// </summary>
    public string? Mark2 { get; set; }

    /// <summary>
    /// 身分證字號
    /// </summary>
    public string? Idnumber { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double? InsureMoney { get; set; }

    /// <summary>
    /// 個人提撥率
    /// </summary>
    public double? PersonalRate { get; set; }

    public double? CompanyRate { get; set; }

    /// <summary>
    /// 應繳金額
    /// </summary>
    public double? RetireMoney { get; set; }

    /// <summary>
    /// 異動年月        
    /// </summary>
    public string? ChangeYearMonth { get; set; }

    /// <summary>
    /// 異動別
    /// </summary>
    public string? TransMark { get; set; }

    /// <summary>
    /// 資料異動日期時間
    /// </summary>
    public string? TransDate { get; set; }

    /// <summary>
    /// 異動原因
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// 異動金額
    /// </summary>
    public double? ChangeMoney { get; set; }

    /// <summary>
    /// 異動內容
    /// </summary>
    public string? ChangeContent { get; set; }

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
