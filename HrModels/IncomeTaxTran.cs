using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxTran
{
    /// <summary>
    /// 自動流水號(PK)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 身分證字號/統一編號
    /// </summary>
    public string Idnumber { get; set; } = null!;

    /// <summary>
    /// 稅籍資料主檔代碼
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 所得年度
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 彙總型態(A:年度/F:提前)
    /// </summary>
    public string ArchiveType { get; set; } = null!;

    /// <summary>
    /// 所得稅類別代碼
    /// </summary>
    public int IncomeTaxTypeId { get; set; }

    public int? CareerTypeId { get; set; }

    /// <summary>
    /// 應稅金額
    /// </summary>
    public double TaxableIncome { get; set; }

    /// <summary>
    /// 扣繳稅額
    /// </summary>
    public double IncomeTax { get; set; }

    /// <summary>
    /// 給付總額
    /// </summary>
    public double PayAmount { get; set; }

    /// <summary>
    /// 所得彙總資料明細編號
    /// </summary>
    public string? Aut { get; set; }

    /// <summary>
    /// 扣稅率
    /// </summary>
    public double TaxRate { get; set; }

    /// <summary>
    /// 扣繳日期
    /// </summary>
    public DateTime ApplyDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 資料鎖定註記
    /// </summary>
    public bool LockFlag { get; set; }

    /// <summary>
    /// 所得稅彙總批號
    /// </summary>
    public string TaxFormNo { get; set; } = null!;

    /// <summary>
    /// 所得人身分別(Y:員工/N:非員工/C:公司)
    /// </summary>
    public string PayerType { get; set; } = null!;

    /// <summary>
    /// 所得人姓名
    /// </summary>
    public string PayerName { get; set; } = null!;

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public int NationId { get; set; }

    public bool? NationType { get; set; }

    /// <summary>
    /// 所得人地址
    /// </summary>
    public string PayerAddress { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 勞退金額
    /// </summary>
    public double RetireAmount { get; set; }

    /// <summary>
    /// 自定欄位(所得格式為51，房屋稅藉編碼)
    /// </summary>
    public string? UserDef { get; set; }

    /// <summary>
    /// 資料更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 資料更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 資料建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 資料建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual CareerType? CareerType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum? EmpData { get; set; }

    public virtual IncomeTaxType IncomeTaxType { get; set; } = null!;

    public virtual Nation Nation { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
