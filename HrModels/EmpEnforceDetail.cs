using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpEnforceDetail
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 員工強制扣款項目代碼
    /// </summary>
    public int EmpEnforceId { get; set; }

    /// <summary>
    /// 強制每月扣款代碼
    /// </summary>
    public int EmpEnforceDataId { get; set; }

    /// <summary>
    /// 強制扣款金額
    /// </summary>
    public double EnforceValue { get; set; }

    /// <summary>
    /// 手續費
    /// </summary>
    public double Fee { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpEnforce EmpEnforce { get; set; } = null!;

    public virtual EmpEnforceDatum EmpEnforceData { get; set; } = null!;
}
