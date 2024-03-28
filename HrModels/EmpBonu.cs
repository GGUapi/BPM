using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpBonu
{
    public int Id { get; set; }

    /// <summary>
    /// 獎金年月
    /// </summary>
    public string BonusYearMonth { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 績效參數值
    /// </summary>
    public double RateValue { get; set; }

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int JobTitleId { get; set; }

    /// <summary>
    /// 獎金權數
    /// </summary>
    public double WeightsValue { get; set; }

    /// <summary>
    /// 績效獎金提撥率
    /// </summary>
    public double? BonusAsideRate { get; set; }

    /// <summary>
    /// 獎金權數下限值
    /// </summary>
    public double? BonusLower { get; set; }

    public int? BonusTypeId { get; set; }

    /// <summary>
    /// 雇用別代碼
    /// </summary>
    public int? HireId { get; set; }

    /// <summary>
    /// 績效指標
    /// </summary>
    public double? BonusValue { get; set; }

    /// <summary>
    /// 加碼數
    /// </summary>
    public double? Overweight { get; set; }

    /// <summary>
    /// 本薪
    /// </summary>
    public double? SalaryA { get; set; }

    /// <summary>
    /// 職務加給
    /// </summary>
    public double? SalaryB { get; set; }

    /// <summary>
    /// 業務員提撥標準獎金
    /// </summary>
    public double? SalaryG { get; set; }

    /// <summary>
    /// 標準績效獎金
    /// </summary>
    public double? StandardBonus { get; set; }

    /// <summary>
    /// 標準績效獎金(70%)
    /// </summary>
    public double? BonusH1 { get; set; }

    /// <summary>
    /// 標準績效獎金(30%)
    /// </summary>
    public double? BonusH2 { get; set; }

    /// <summary>
    /// 應減項目
    /// </summary>
    public double? AdjustBonus { get; set; }

    /// <summary>
    /// 核定績效獎金
    /// </summary>
    public double? ApprovedBonus { get; set; }

    /// <summary>
    /// 績效獎金核發數
    /// </summary>
    public double? BonusAmount { get; set; }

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

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual Hire? Hire { get; set; }

    public virtual JobTitle JobTitle { get; set; } = null!;
}
