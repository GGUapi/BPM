using System;
using System.Collections.Generic;

namespace SyscomBPM.Models;

public partial class AspNetUser
{
    public string Id { get; set; } = null!;

    /// <summary>
    /// 帳號
    /// </summary>
    public string? UserName { get; set; }

    public string? NormalizedUserName { get; set; }

    /// <summary>
    /// Email
    /// </summary>
    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }

    public bool EmailConfirmed { get; set; }

    public string? PasswordHash { get; set; }

    public string? SecurityStamp { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool TwoFactorEnabled { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    public bool LockoutEnabled { get; set; }

    public int AccessFailedCount { get; set; }

    /// <summary>
    /// 顯示姓名
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public string? DeptId { get; set; }

    /// <summary>
    /// 部門名稱
    /// </summary>
    public string? DeptName { get; set; }

    /// <summary>
    /// 帳號狀態
    /// </summary>
    public int State { get; set; }

    /// <summary>
    /// 職稱
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public string? TitleId { get; set; }



    public virtual ICollection<AspNetUserClaim> AspNetUserClaims { get; set; } = new List<AspNetUserClaim>();

    public virtual ICollection<AspNetUserLogin> AspNetUserLogins { get; set; } = new List<AspNetUserLogin>();

    public virtual ICollection<AspNetUserToken> AspNetUserTokens { get; set; } = new List<AspNetUserToken>();

    public virtual ICollection<AspNetRole> Roles { get; set; } = new List<AspNetRole>();
}
