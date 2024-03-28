using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Function
{
    /// <summary>
    /// ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 上層節點代碼
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// 群組
    /// </summary>
    public string? RouterGroup { get; set; }

    /// <summary>
    /// 名稱
    /// </summary>
    public string? RouterName { get; set; }

    /// <summary>
    /// 程式路徑
    /// </summary>
    public string? RouterPath { get; set; }

    /// <summary>
    /// 選單名稱
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 層級
    /// </summary>
    public int Layers { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 有效
    /// </summary>
    public bool Enabled { get; set; }

    public virtual ICollection<RoleFunction> RoleFunctions { get; set; } = new List<RoleFunction>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<User> UsersNavigation { get; set; } = new List<User>();
}
