using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpLabor
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 勞就保月投保薪資
    /// </summary>
    public double InsureMoney { get; set; }

    /// <summary>
    /// 職保月投保薪資
    /// </summary>
    public double? HurtMoney { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public double? PersonalMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double? CompanyMoney { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 投保條件代碼
    /// </summary>
    public int InsureConditionId { get; set; }

    /// <summary>
    /// 檢查註記
    /// </summary>
    public string CheckFlag { get; set; } = null!;

    /// <summary>
    /// 狀態
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// 普通事故保險費個人負擔
    /// </summary>
    public double? PersonalGeneral { get; set; }

    /// <summary>
    /// 就業保險費個人負擔
    /// </summary>
    public double? PersonalJob { get; set; }

    /// <summary>
    /// 職業災害保險費個人負擔
    /// </summary>
    public double? PersonalHurt { get; set; }

    /// <summary>
    /// 普通事故保險費公司負擔
    /// </summary>
    public double? CompanyGeneral { get; set; }

    /// <summary>
    /// 就業保險費公司負擔
    /// </summary>
    public double? CompanyJob { get; set; }

    /// <summary>
    /// 職業災害保險費公司負擔
    /// </summary>
    public double? CompanyHurt { get; set; }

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

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual InsureCondition InsureCondition { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
