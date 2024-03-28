using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class HealthRateWork
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 費率
    /// </summary>
    public double? Rate { get; set; }

    /// <summary>
    /// 雇主負擔比例(受雇者)
    /// </summary>
    public double? HirerRate { get; set; }

    /// <summary>
    /// 員工負擔比例(受雇者)
    /// </summary>
    public double? EmpRate { get; set; }

    /// <summary>
    /// 政府負擔比例(受雇者)
    /// </summary>
    public double? GoverRate { get; set; }

    /// <summary>
    /// 最大眷口數
    /// </summary>
    public int? MostPeople { get; set; }

    /// <summary>
    /// 平均眷口數
    /// </summary>
    public double? AvgPeople { get; set; }

    /// <summary>
    /// 費率(雇主)
    /// </summary>
    public double? BossRate { get; set; }

    /// <summary>
    /// 雇主負擔比例(雇主)
    /// </summary>
    public double? BossHirerRate { get; set; }

    /// <summary>
    /// 員工負擔比例(雇主)
    /// </summary>
    public double? BossEmpRate { get; set; }

    /// <summary>
    /// 政府負擔比例(雇主)
    /// </summary>
    public double? BossGoverRate { get; set; }

    public double? MinimumWage { get; set; }

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 失效日
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int? CompanyId { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual EmpDatum? CreateUser { get; set; }

    public virtual EmpDatum? UpdateUser { get; set; }
}
