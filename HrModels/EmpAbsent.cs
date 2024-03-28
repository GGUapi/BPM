using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpAbsent
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public int AbsentId { get; set; }

    /// <summary>
    /// 開始時間
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 結束時間
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 請假時數
    /// </summary>
    public double AbsentAmount { get; set; }

    /// <summary>
    /// 核准(y:是/n:否/e:異常)
    /// </summary>
    public string Approved { get; set; } = null!;

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 請假事由
    /// </summary>
    public string? AbsentReason { get; set; }

    /// <summary>
    /// 代理人員工代碼
    /// </summary>
    public int? AgentEmpDataId { get; set; }

    /// <summary>
    /// 是否檢核
    /// </summary>
    public bool CheckFlag { get; set; }

    /// <summary>
    /// 工作時數
    /// </summary>
    public double? WorkHours { get; set; }

    /// <summary>
    /// 已付款註記
    /// </summary>
    public string? PayFlag { get; set; }

    /// <summary>
    /// 發薪批號
    /// </summary>
    public string? SalaryFormNo { get; set; }

    /// <summary>
    /// 彈性上班時間
    /// </summary>
    public double? FlexibleTime { get; set; }

    /// <summary>
    /// 金額
    /// </summary>
    public double? Amt { get; set; }

    public int? RelayId { get; set; }

    /// <summary>
    /// 代申請人員工代碼
    /// </summary>
    public int? ApplyEmpDataId { get; set; }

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

    public virtual Absent Absent { get; set; } = null!;

    public virtual EmpDatum? AgentEmpData { get; set; }

    public virtual EmpDatum? ApplyEmpData { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetails { get; set; } = new List<EmpWriteOffAbsentDetail>();

    public virtual EmpAbsentRelay? Relay { get; set; }
}
