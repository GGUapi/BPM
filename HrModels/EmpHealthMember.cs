using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpHealthMember
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 稱謂主檔代碼
    /// </summary>
    public int RelativesId { get; set; }

    /// <summary>
    /// 投保人姓名
    /// </summary>
    public string InsureName { get; set; } = null!;

    /// <summary>
    /// 投保人身份證字號
    /// </summary>
    public string InsureIdnumber { get; set; } = null!;

    /// <summary>
    /// 投保人生日
    /// </summary>
    public DateTime InsureBirthDay { get; set; }

    /// <summary>
    /// 投保條件代碼
    /// </summary>
    public int InsureConditionId { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 本國籍:true/外國籍:false
    /// </summary>
    public bool NationType { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual ICollection<EmpHealthYear> EmpHealthYears { get; set; } = new List<EmpHealthYear>();

    public virtual ICollection<EmpInsureCostAdjust> EmpInsureCostAdjusts { get; set; } = new List<EmpInsureCostAdjust>();

    public virtual InsureCondition InsureCondition { get; set; } = null!;

    public virtual Relative Relatives { get; set; } = null!;
}
