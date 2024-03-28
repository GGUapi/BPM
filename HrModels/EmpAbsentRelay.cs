using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpAbsentRelay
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
    /// 簽核狀態
    /// </summary>
    public string? SignStatus { get; set; }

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

    public double? FlexibleTime { get; set; }

    public bool? Failure { get; set; }

    public string? Cancel { get; set; }

    /// <summary>
    /// 代申請人員工代碼
    /// </summary>
    public int? ApplyEmpDataId { get; set; }

    public virtual Absent Absent { get; set; } = null!;

    public virtual EmpDatum? AgentEmpData { get; set; }

    public virtual EmpDatum? ApplyEmpData { get; set; }

    public virtual ICollection<EmpAbsentSignStep> EmpAbsentSignSteps { get; set; } = new List<EmpAbsentSignStep>();

    public virtual ICollection<EmpAbsent> EmpAbsents { get; set; } = new List<EmpAbsent>();

    public virtual EmpDatum EmpData { get; set; } = null!;
}
