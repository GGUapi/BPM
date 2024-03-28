using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpMilitary
{
    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 兵役年資
    /// </summary>
    public decimal? MilitaryYear { get; set; }

    /// <summary>
    /// 兵役別識別碼
    /// </summary>
    public int? MilitaryId { get; set; }

    /// <summary>
    /// 軍種(0=陸軍/1=海軍/2=空軍)
    /// </summary>
    public int? MilitaryBranch { get; set; }

    /// <summary>
    /// 兵種(步兵、砲兵、裝甲兵、工兵、憲兵.....)
    /// </summary>
    public string? TypeOfBranch { get; set; }

    /// <summary>
    /// 退伍軍階(下士、少尉、少校.....)
    /// </summary>
    public string? MilitaryRank { get; set; }

    /// <summary>
    /// 是否為志願役(0=否/1=是)
    /// </summary>
    public bool VolunteerMilitary { get; set; }

    /// <summary>
    /// 服役日期(起)入營時間
    /// </summary>
    public DateTime? MilitaryBeginDate { get; set; }

    /// <summary>
    /// 服役日期(迄)退伍生效時間
    /// </summary>
    public DateTime? MilitaryEndDate { get; set; }

    /// <summary>
    /// 兵役備註
    /// </summary>
    public string? MilitaryMemo { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
