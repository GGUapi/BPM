using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class F7organViewCurrDeptTree
{
    public long AutoCounter { get; set; }

    public string? DeptId { get; set; }

    public string? ParentDept { get; set; }

    public string? GradeId { get; set; }

    public string? GradeName { get; set; }

    public short? GradeNum { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public byte? ExpandFlag { get; set; }

    public byte? Enabled { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? DisplayName { get; set; }

    public string? ShowDeptName { get; set; }

    public string? CompanyId { get; set; }

    public string? EnterpriseId { get; set; }

    public string? TitleName { get; set; }

    public string? DeptBoss { get; set; }
}
