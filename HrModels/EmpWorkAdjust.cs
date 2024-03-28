using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpWorkAdjust
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 調整類別
    /// </summary>
    public string WorkAdjustType { get; set; } = null!;

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int? AbsentId { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 加班申請時數
    /// </summary>
    public double? OvertimeApplication { get; set; }

    /// <summary>
    /// 加班實際時數
    /// </summary>
    public double? OvertimeReal { get; set; }

    /// <summary>
    /// 調整時數
    /// </summary>
    public double? AdjustAmount { get; set; }

    /// <summary>
    /// 補休時數
    /// </summary>
    public double? RestAmount { get; set; }

    /// <summary>
    /// 核准註記
    /// </summary>
    public string ApprovedFlag { get; set; } = null!;

    /// <summary>
    /// 已付款註記
    /// </summary>
    public string PayFlag { get; set; } = null!;

    /// <summary>
    /// 是否需工作
    /// </summary>
    public bool? WorkFlag { get; set; }

    public string? OffType { get; set; }

    /// <summary>
    /// 執行日期
    /// </summary>
    public DateTime ExcuteDate { get; set; }

    /// <summary>
    /// 出勤部門代碼
    /// </summary>
    public int? SupportDeptId { get; set; }

    /// <summary>
    /// 發薪批號
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 調整內容
    /// </summary>
    public string? AdjustContext { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double WorkHours { get; set; }

    public double? HourlyWage { get; set; }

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

    /// <summary>
    /// 是否轉補休
    /// </summary>
    public bool? ToRest { get; set; }

    public bool? ToPay { get; set; }

    /// <summary>
    /// 是否用餐
    /// </summary>
    public string? HaveDinning { get; set; }

    /// <summary>
    /// 誤餐費
    /// </summary>
    public bool? EatFee { get; set; }

    /// <summary>
    /// 檢查註記
    /// </summary>
    public bool? CheckFlag { get; set; }

    /// <summary>
    /// 用餐時間
    /// </summary>
    public double? CutTime { get; set; }

    /// <summary>
    /// 加班原因代碼
    /// </summary>
    public int? OvertimeId { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 員工班表明細ID
    /// </summary>
    public int? EmpScheduleDetailId { get; set; }

    /// <summary>
    /// 作息類別代碼
    /// </summary>
    public int? TimetableId { get; set; }

    public virtual Absent? Absent { get; set; }

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpHoliday> EmpHolidays { get; set; } = new List<EmpHoliday>();

    public virtual EmpScheduleDetail? EmpScheduleDetail { get; set; }

    public virtual ICollection<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetailOverdraftEmpWorkAdjusts { get; set; } = new List<EmpWriteOffAbsentDetail>();

    public virtual ICollection<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetailWritenOffEmpWorkAdjusts { get; set; } = new List<EmpWriteOffAbsentDetail>();

    public virtual Overtime? Overtime { get; set; }

    public virtual Dept? SupportDept { get; set; }

    public virtual Timetable? Timetable { get; set; }

    public virtual User? UpdateUser { get; set; }
}
