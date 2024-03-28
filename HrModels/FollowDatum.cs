using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class FollowDatum
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 追蹤日期
    /// </summary>
    public DateTime FollowDate { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string Note { get; set; } = null!;

    /// <summary>
    /// 追蹤人員
    /// </summary>
    public int Follower { get; set; }

    public virtual EmpDatum FollowerNavigation { get; set; } = null!;

    public virtual RecruitDatum RecruitData { get; set; } = null!;
}
