using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpEnforce
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 扣款類別(1.國稅局,2.法院) 
    /// </summary>
    public string EnforceType { get; set; } = null!;

    /// <summary>
    /// 發函文號
    /// </summary>
    public string OfficialDocNo { get; set; } = null!;

    /// <summary>
    /// 發函日期
    /// </summary>
    public DateTime? OfficialDocDate { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 發函單位
    /// </summary>
    public string? OfficialSector { get; set; }

    /// <summary>
    /// 債權人
    /// </summary>
    public string Creditor { get; set; } = null!;

    /// <summary>
    /// 總金額
    /// </summary>
    public double TotalAmount { get; set; }

    /// <summary>
    /// 累計已還金額
    /// </summary>
    public double? AmountPaid { get; set; }

    /// <summary>
    /// 狀態
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 還款比例
    /// </summary>
    public double RepaymentRate { get; set; }

    /// <summary>
    /// 手續費
    /// </summary>
    public double Fee { get; set; }

    /// <summary>
    /// 匯款銀行
    /// </summary>
    public string? BankName { get; set; }

    /// <summary>
    /// 帳號
    /// </summary>
    public string? Account { get; set; }

    /// <summary>
    /// 帳戶
    /// </summary>
    public string? AccountName { get; set; }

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

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpEnforceDetail> EmpEnforceDetails { get; set; } = new List<EmpEnforceDetail>();
}
