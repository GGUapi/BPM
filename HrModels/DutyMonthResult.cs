using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyMonthResult
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 固定時數
    /// </summary>
    public double? StandardHours { get; set; }

    /// <summary>
    /// 應出勤時數
    /// </summary>
    public double? DutyS { get; set; }

    /// <summary>
    /// 實際出勤時數
    /// </summary>
    public double? DutyR { get; set; }

    /// <summary>
    /// 加班時數
    /// </summary>
    public double? Ot { get; set; }

    /// <summary>
    /// 全薪假
    /// </summary>
    public double? AbA { get; set; }

    /// <summary>
    /// 半薪假
    /// </summary>
    public double? AbH { get; set; }

    /// <summary>
    /// 無薪假
    /// </summary>
    public double? AbN { get; set; }

    /// <summary>
    /// 加班費(時薪)
    /// </summary>
    public int? Otsalary { get; set; }

    /// <summary>
    /// 有薪假(時薪)
    /// </summary>
    public int? Absalary { get; set; }

    /// <summary>
    /// 已付款註記
    /// </summary>
    public bool? PayFlag { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 計薪時數
    /// </summary>
    public double? SalaryHours { get; set; }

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

    public virtual User? CreateUser { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual User? UpdateUser { get; set; }
}
