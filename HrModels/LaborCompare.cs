using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LaborCompare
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
    /// 特殊碼
    /// </summary>
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 身分證字號
    /// </summary>
    public string? Idnumber { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double? InsureMoney { get; set; }

    /// <summary>
    /// 保險年月
    /// </summary>
    public string? InsureYearMonth { get; set; }

    /// <summary>
    /// 檢查註記
    /// </summary>
    public string? CheckFlag { get; set; }

    /// <summary>
    /// 勞保投保日
    /// </summary>
    public DateTime? LaborDate { get; set; }

    /// <summary>
    /// 員工姓名
    /// </summary>
    public string? EmpName { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public double? PersonalMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double? CompanyMoney { get; set; }

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
