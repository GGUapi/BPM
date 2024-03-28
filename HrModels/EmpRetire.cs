using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpRetire
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// ESS申請單號
    /// </summary>
    public string? FormNoEss { get; set; }

    /// <summary>
    /// 申請日期
    /// </summary>
    public DateTime ApplyDate { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 年資起算日
    /// </summary>
    public DateTime HistoryDate { get; set; }

    /// <summary>
    /// 工作年資(年)
    /// </summary>
    public int? HistoryYear { get; set; }

    /// <summary>
    /// 工作年資(月)
    /// </summary>
    public int? HistoryMonth { get; set; }

    /// <summary>
    /// 工作年資(日)
    /// </summary>
    public int? HistoryDay { get; set; }

    /// <summary>
    /// 狀態(n=新制/o=舊制)
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 退休類別(10=自行退休/20=屆齡退休)
    /// </summary>
    public int RetireType { get; set; }

    /// <summary>
    /// 退休原因
    /// </summary>
    public string? RetireReason { get; set; }

    /// <summary>
    /// 預計退休日
    /// </summary>
    public DateTime RetireDate { get; set; }

    /// <summary>
    /// 平均工資
    /// </summary>
    public int AverageSalary { get; set; }

    /// <summary>
    /// 是否工友轉從業
    /// </summary>
    public bool? IsWorkerToPractitioner { get; set; }

    /// <summary>
    /// 工友退休金
    /// </summary>
    public int? WorkerRetirementFund { get; set; }

    /// <summary>
    /// 工友補償金
    /// </summary>
    public int? WorkerCompensationFund { get; set; }

    /// <summary>
    /// 試算結果
    /// </summary>
    public int CalculateTotal { get; set; }

    /// <summary>
    /// 退休金計算
    /// </summary>
    public string? RetireExpression { get; set; }

    /// <summary>
    /// 補償金計算
    /// </summary>
    public string? CompensationExpression { get; set; }

    /// <summary>
    /// 傳票號碼
    /// </summary>
    public string? VoucherNo { get; set; }

    /// <summary>
    /// 付款日期
    /// </summary>
    public DateTime? PaymentDate { get; set; }

    /// <summary>
    /// 付款狀態(0=未付款/1=已付款)
    /// </summary>
    public bool IsPayment { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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

    public virtual EmpDatum EmpData { get; set; } = null!;
}
