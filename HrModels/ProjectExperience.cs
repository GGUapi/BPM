using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ProjectExperience
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼ID
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 專案名稱
    /// </summary>
    public string? ProjectName { get; set; }

    /// <summary>
    /// 專案概述
    /// </summary>
    public string? ProjectOverview { get; set; }

    /// <summary>
    /// 專案期程起
    /// </summary>
    public string? DurationStart { get; set; }

    /// <summary>
    /// 專案期程迄
    /// </summary>
    public string? DurationEnd { get; set; }

    /// <summary>
    /// 專案人數
    /// </summary>
    public int? ProjectNumber { get; set; }

    /// <summary>
    /// 專案角色
    /// </summary>
    public string? ProjectRole { get; set; }

    /// <summary>
    /// 使用技術
    /// </summary>
    public string? UseTechnology { get; set; }

    /// <summary>
    /// 作業環境及工具
    /// </summary>
    public string? EnvironmentTools { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
