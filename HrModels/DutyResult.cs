using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyResult
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 比對結果類別
    /// </summary>
    public string? ResultType { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime? BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int? AbsentId { get; set; }

    /// <summary>
    /// 加班或請假時數
    /// </summary>
    public double? DutyAmount { get; set; }

    /// <summary>
    /// 補休時數
    /// </summary>
    public double? RestAmount { get; set; }

    /// <summary>
    /// 核准註記
    /// </summary>
    public bool ApprovedFlag { get; set; }

    /// <summary>
    /// 已付款註記
    /// </summary>
    public string PayFlag { get; set; } = null!;

    /// <summary>
    /// 當日是否需工作
    /// </summary>
    public bool? WorkFlag { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 免稅加班時數
    /// </summary>
    public double? H1 { get; set; }

    /// <summary>
    /// 免稅加班時數
    /// </summary>
    public double? H2 { get; set; }

    /// <summary>
    /// 免稅加班時數
    /// </summary>
    public double? H3 { get; set; }

    /// <summary>
    /// 免稅加班時數
    /// </summary>
    public double? H4 { get; set; }

    /// <summary>
    /// 免稅加班時數
    /// </summary>
    public double? H5 { get; set; }

    /// <summary>
    /// 應稅加班時數
    /// </summary>
    public double? Th1 { get; set; }

    /// <summary>
    /// 應稅加班時數
    /// </summary>
    public double? Th2 { get; set; }

    /// <summary>
    /// 應稅加班時數
    /// </summary>
    public double? Th3 { get; set; }

    /// <summary>
    /// 應稅加班時數
    /// </summary>
    public double? Th4 { get; set; }

    /// <summary>
    /// 應稅加班時數
    /// </summary>
    public double? Th5 { get; set; }

    /// <summary>
    /// 各級加班費率
    /// </summary>
    public double? Rate1 { get; set; }

    /// <summary>
    /// 各級加班費率
    /// </summary>
    public double? Rate2 { get; set; }

    /// <summary>
    /// 各級加班費率
    /// </summary>
    public double? Rate3 { get; set; }

    /// <summary>
    /// 各級加班費率
    /// </summary>
    public double? Rate4 { get; set; }

    /// <summary>
    /// 各級加班費率
    /// </summary>
    public double? Rate5 { get; set; }

    /// <summary>
    /// 發薪批號
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime? ExcuteDate { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 班別代碼
    /// </summary>
    public int? ClassId { get; set; }

    /// <summary>
    /// 班別起始時間
    /// </summary>
    public string? ClassStartTime { get; set; }

    /// <summary>
    /// 班別結束時間
    /// </summary>
    public string? ClassEndTime { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double? WorkHours { get; set; }

    /// <summary>
    /// 刷進時間
    /// </summary>
    public DateTime? InTime { get; set; }

    /// <summary>
    /// 刷出時間
    /// </summary>
    public DateTime? OutTime { get; set; }

    /// <summary>
    /// 上班緩衝時間
    /// </summary>
    public int? WorkBuffer { get; set; }

    /// <summary>
    /// 遲到時間
    /// </summary>
    public int? LateTime { get; set; }

    /// <summary>
    /// 早退時間
    /// </summary>
    public int? EarlyLeaveTime { get; set; }

    /// <summary>
    /// 彈性上班時間
    /// </summary>
    public double? FlexibleTime { get; set; }

    /// <summary>
    /// 曠職轉假單
    /// </summary>
    public bool? Awl { get; set; }

    /// <summary>
    /// 休假類別
    /// </summary>
    public string? OffType { get; set; }

    /// <summary>
    /// 時間字串
    /// </summary>
    public string? TimeChar { get; set; }

    public virtual Absent? Absent { get; set; }

    public virtual Class? Class { get; set; }

    public virtual Dept? Dept { get; set; }

    public virtual EmpDatum? EmpData { get; set; }
}
