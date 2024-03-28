using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitProject
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 專案名稱
    /// </summary>
    public string ProjectName { get; set; } = null!;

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

    public virtual RecruitDatum RecruitData { get; set; } = null!;
}
