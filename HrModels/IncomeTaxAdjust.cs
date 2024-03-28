using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxAdjust
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 稅籍資料代碼
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 發薪日
    /// </summary>
    public DateTime? ExcuteDate { get; set; }

    /// <summary>
    /// 給付總額
    /// </summary>
    public double? PayTotalAmount { get; set; }

    /// <summary>
    /// 所得稅類別代碼
    /// </summary>
    public int IncomeTaxTypeId { get; set; }

    /// <summary>
    /// PNID
    /// </summary>
    public int? Pnid { get; set; }

    /// <summary>
    /// 扣繳稅額
    /// </summary>
    public double? TaxAmount { get; set; }

    /// <summary>
    /// 給付淨額
    /// </summary>
    public double? PayClearAmount { get; set; }

    /// <summary>
    /// 所得年月
    /// </summary>
    public string? IncomeYearMonth { get; set; }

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
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual IncomeTaxType IncomeTaxType { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
