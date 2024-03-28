using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpLayoff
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
    /// 資遣原因
    /// </summary>
    public string LayoffReason { get; set; } = null!;

    /// <summary>
    /// 預告起算日期
    /// </summary>
    public DateTime PreviewDate { get; set; }

    /// <summary>
    /// 法定提前預告天數
    /// </summary>
    public int PreviewDay { get; set; }

    /// <summary>
    /// 勞動契約預設終止日
    /// </summary>
    public DateTime PresetLayoffDate { get; set; }

    /// <summary>
    /// 勞動契約終止日
    /// </summary>
    public DateTime LayoffDate { get; set; }

    /// <summary>
    /// 預告期間天數
    /// </summary>
    public int OverDay { get; set; }

    /// <summary>
    /// 平均工資
    /// </summary>
    public int AverageSalary { get; set; }

    /// <summary>
    /// 試算總計
    /// </summary>
    public int CalculateTotal { get; set; }

    /// <summary>
    /// 資遣費
    /// </summary>
    public int LayoffAmount { get; set; }

    /// <summary>
    /// 預告工資
    /// </summary>
    public int PreviewAmount { get; set; }

    /// <summary>
    /// 資遣費計算
    /// </summary>
    public string? LayoffExpression { get; set; }

    /// <summary>
    /// 預告工資計算
    /// </summary>
    public string? PreviewExpression { get; set; }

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
    /// 狀態(n=新制/o=舊制)
    /// </summary>
    public string? Status { get; set; }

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
