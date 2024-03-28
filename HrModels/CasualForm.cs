using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CasualForm
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int CostId { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime ExcuteDate { get; set; }

    /// <summary>
    /// 班別代碼
    /// </summary>
    public int? ClassId { get; set; }

    /// <summary>
    /// 預定上班時間
    /// </summary>
    public string? DefaultStartTime { get; set; }

    /// <summary>
    /// 預定下班時間
    /// </summary>
    public string? DefaultEndTime { get; set; }

    /// <summary>
    /// 預定上班時數
    /// </summary>
    public double? DefaultWorkHours { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public string? EndTime { get; set; }

    /// <summary>
    /// 用餐時數
    /// </summary>
    public double? DiningHours { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double? WorkHours { get; set; }

    /// <summary>
    /// 計薪單位
    /// </summary>
    public string? SalaryUnit { get; set; }

    /// <summary>
    /// 薪資
    /// </summary>
    public double? Salary { get; set; }

    /// <summary>
    /// 車馬費
    /// </summary>
    public double? Allowance { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string? CardNo { get; set; }

    /// <summary>
    /// 卡號延用
    /// </summary>
    public bool? CardKeep { get; set; }

    /// <summary>
    /// 現金發放標記
    /// </summary>
    public bool? CashFlag { get; set; }

    /// <summary>
    /// 本日薪資總合
    /// </summary>
    public double? DaySalary { get; set; }

    /// <summary>
    /// 投保身分
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 勞保個人負擔
    /// </summary>
    public double? PersonalLabor { get; set; }

    /// <summary>
    /// 勞保公司負擔
    /// </summary>
    public double? CompanyLabor { get; set; }

    /// <summary>
    /// 勞退公司負擔
    /// </summary>
    public double? CompanyRetirement { get; set; }

    /// <summary>
    /// 臨時工計薪批號
    /// </summary>
    public string? CasualFormNo { get; set; }

    public int? PortalCasualFormId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual Cost Cost { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
