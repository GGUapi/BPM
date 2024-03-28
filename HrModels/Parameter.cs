using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Parameter
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 參數模組
    /// </summary>
    public string ParameterModule { get; set; } = null!;

    /// <summary>
    /// 參數群組代碼
    /// </summary>
    public string ParameterGroupCode { get; set; } = null!;

    /// <summary>
    /// 參數群組名稱
    /// </summary>
    public string? ParameterGroupName { get; set; }

    /// <summary>
    /// 參數代碼
    /// </summary>
    public string ParameterCode { get; set; } = null!;

    /// <summary>
    /// 參數名稱
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// 參數值
    /// </summary>
    public double? Amount { get; set; }

    /// <summary>
    /// 單位
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// 權限開放
    /// </summary>
    public bool OpenPermissions { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }
}
