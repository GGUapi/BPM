using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpChange
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 員工異動類別
    /// </summary>
    public string? EmpChangeType { get; set; }

    /// <summary>
    /// 申請日期
    /// </summary>
    public DateTime ApplyDate { get; set; }

    /// <summary>
    /// 核准日期
    /// </summary>
    public DateTime ApprovedDate { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 異動原因
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// 異動結果
    /// </summary>
    public string? ChangeResult { get; set; }

    /// <summary>
    /// 異動狀態
    /// </summary>
    public string? ChangeStatus { get; set; }

    /// <summary>
    /// 異動方式
    /// </summary>
    public string? ChangeWay { get; set; }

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

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    public virtual ICollection<EmpChangeDetail> EmpChangeDetails { get; set; } = new List<EmpChangeDetail>();

    public virtual ICollection<EmpChangeItem> EmpChangeItems { get; set; } = new List<EmpChangeItem>();

    public virtual EmpDatum? EmpData { get; set; }

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();
}
