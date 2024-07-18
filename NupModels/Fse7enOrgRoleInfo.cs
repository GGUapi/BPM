using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgRoleInfo
{
    public int AutoCounter { get; set; }

    public string? RoleId { get; set; }

    public string? DisplayName { get; set; }

    public short? Version { get; set; }

    public short? SortOrder { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public short? DeptOption { get; set; }

    public string? Email { get; set; }

    public string? Notes { get; set; }

    public string? UserLang { get; set; }

    public string? OpenDeptId { get; set; }

    public string? OpenDeptValue { get; set; }

    public string? OpenDeptPrompt { get; set; }

    public string? OpenPeopleId { get; set; }

    public string? OpenPeopleValue { get; set; }

    public string? OpenPeoplePrompt { get; set; }

    public string? OwnerId { get; set; }

    public string? Category { get; set; }

    public string? Json1 { get; set; }

    public string? Json2 { get; set; }
}
