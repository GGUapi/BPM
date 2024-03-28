using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class BonusTypeDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 績效類別代碼
    /// </summary>
    public int BonusTypeId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual BonusType BonusType { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;
}
