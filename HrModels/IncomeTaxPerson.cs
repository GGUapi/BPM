using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class IncomeTaxPerson
{
    public int Id { get; set; }

    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 稅藉資料ID
    /// </summary>
    public int TaxAreaId { get; set; }

    /// <summary>
    /// 身分證字號
    /// </summary>
    public string Idnumber { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    public string? NameEn { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    public string? Sex { get; set; }

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public int NationId { get; set; }

    public int? CareerTypeId { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string Address { get; set; } = null!;

    public string RegisterAddress { get; set; } = null!;

    public DateTime? AssumeDate { get; set; }

    public DateTime? LeaveDate { get; set; }

    public bool NationType { get; set; }

    public string? TaxFormNo { get; set; }

    /// <summary>
    /// 扣繳人身分別(Y:員工/N:非員工/C:公司)
    /// </summary>
    public string PayerType { get; set; } = null!;

    /// <summary>
    /// 已付款
    /// </summary>
    public bool PayFlag { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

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

    public virtual CareerType? CareerType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum? EmpData { get; set; }

    public virtual Nation Nation { get; set; } = null!;

    public virtual TaxArea TaxArea { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
