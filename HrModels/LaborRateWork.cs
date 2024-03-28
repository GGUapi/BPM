using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class LaborRateWork
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 適用就業保險-普通事故保險費費率
    /// </summary>
    public double? SuitGeneralRate { get; set; }

    /// <summary>
    /// 適用就業保險-普通事故保險費雇主負擔比例
    /// </summary>
    public double? SuitGeneralHirer { get; set; }

    /// <summary>
    /// 適用就業保險-普通事故保險費員工負擔比例
    /// </summary>
    public double? SuitGeneralEmp { get; set; }

    /// <summary>
    /// 適用就業保險-普通事故保險費政府負擔比例
    /// </summary>
    public double? SuitGeneralGover { get; set; }

    /// <summary>
    /// 適用就業保險-就業保險費費率
    /// </summary>
    public double? SuitJobRate { get; set; }

    /// <summary>
    /// 適用就業保險-就業保險費雇主負擔比例
    /// </summary>
    public double? SuitJobHirer { get; set; }

    /// <summary>
    /// 適用就業保險-就業保險費員工負擔比例
    /// </summary>
    public double? SuitJobEmp { get; set; }

    /// <summary>
    /// 適用就業保險-就業保險費政府負擔比例
    /// </summary>
    public double? SuitJobGover { get; set; }

    /// <summary>
    /// 適用就業保險-職業災害保險費率
    /// </summary>
    public double? SuitHurtRate { get; set; }

    /// <summary>
    /// 適用就業保險-職業災害保險雇主負擔比例
    /// </summary>
    public double? SuitHurtHirer { get; set; }

    /// <summary>
    /// 適用就業保險-職業災害保險員工負擔比例
    /// </summary>
    public double? SuitHurtEmp { get; set; }

    /// <summary>
    /// 適用就業保險-職業災害保險政府負擔比例
    /// </summary>
    public double? SuitHurtGover { get; set; }

    /// <summary>
    /// 不適用就業保險-普通事故保險費費率
    /// </summary>
    public double? UnSuitGeneralRate { get; set; }

    /// <summary>
    /// 不適用就業保險-普通事故保險費雇主負擔比例
    /// </summary>
    public double? UnSuitGeneralHirer { get; set; }

    /// <summary>
    /// 不適用就業保險-普通事故保險費員工負擔比例
    /// </summary>
    public double? UnSuitGeneralEmp { get; set; }

    /// <summary>
    /// 不適用就業保險-普通事故保險費政府負擔比例
    /// </summary>
    public double? UnSuitGeneralGover { get; set; }

    /// <summary>
    /// 不適用就業保險-職業災害保險費率
    /// </summary>
    public double? UnSuitHurtRate { get; set; }

    /// <summary>
    /// 不適用就業保險-職業災害保險雇主負擔比例
    /// </summary>
    public double? UnSuitHurtHirer { get; set; }

    /// <summary>
    /// 不適用就業保險-職業災害保險員工負擔比例
    /// </summary>
    public double? UnSuitHurtEmp { get; set; }

    /// <summary>
    /// 不適用就業保險-職業災害保險政府負擔比例
    /// </summary>
    public double? UnSuitHurtGover { get; set; }

    /// <summary>
    /// 積欠工資墊償費率
    /// </summary>
    public double? PaySalRate { get; set; }

    /// <summary>
    /// 積欠工資墊償雇主負擔比例
    /// </summary>
    public double? PaySalHirer { get; set; }

    /// <summary>
    /// 積欠工資墊償員工負擔比例
    /// </summary>
    public double? PaySalEmp { get; set; }

    /// <summary>
    /// 積欠工資墊償政府負擔比例
    /// </summary>
    public double? PaySalGover { get; set; }

    /// <summary>
    /// 只適用職業災害保險-職業災害保險費率
    /// </summary>
    public double? OnlyHurtRate { get; set; }

    /// <summary>
    /// 只適用職業災害保險-職業災害保險雇主負擔比例
    /// </summary>
    public double? OnlyHurtHirer { get; set; }

    /// <summary>
    /// 只適用職業災害保險-職業災害保險員工負擔比例
    /// </summary>
    public double? OnlyHurtEmp { get; set; }

    /// <summary>
    /// 只適用職業災害保險-職業災害保險政府負擔比例
    /// </summary>
    public double? OnlyHurtGover { get; set; }

    /// <summary>
    /// 每月最低薪資
    /// </summary>
    public double? MinimumWage { get; set; }

    /// <summary>
    /// 職災最高投保薪資
    /// </summary>
    public double? SuitHurtMax { get; set; }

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
}
