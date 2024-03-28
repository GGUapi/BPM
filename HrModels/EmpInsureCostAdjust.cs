using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpInsureCostAdjust
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 保險別(L:勞保/H:健保/R:勞退)
    /// </summary>
    public string InsureType { get; set; } = null!;

    /// <summary>
    /// 調整類別(P:個人/C:公司)
    /// </summary>
    public string AdjustType { get; set; } = null!;

    /// <summary>
    /// 投保者(1:本人/2:眷屬)
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// 員工眷保代碼
    /// </summary>
    public int? EmpHealthMemberId { get; set; }

    /// <summary>
    /// 追捕年月
    /// </summary>
    public string AdjustMonth { get; set; } = null!;

    /// <summary>
    /// 追捕計薪日
    /// </summary>
    public DateTime SalaryDate { get; set; }

    /// <summary>
    /// 加減項(+/-)
    /// </summary>
    public string Operator { get; set; } = null!;

    /// <summary>
    /// 調整金額
    /// </summary>
    public double AdjustAmount { get; set; }

    /// <summary>
    /// 原因
    /// </summary>
    public string? Reason { get; set; }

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

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpHealthMember? EmpHealthMember { get; set; }

    public virtual User? UpdateUser { get; set; }
}
