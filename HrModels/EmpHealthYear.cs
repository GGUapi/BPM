using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpHealthYear
{
    /// <summary>
    /// 自動流水號(PK)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 員工眷屬代碼
    /// </summary>
    public int? EmpHealthMemberId { get; set; }

    /// <summary>
    /// 健保年度
    /// </summary>
    public string HealthYear { get; set; } = null!;

    /// <summary>
    /// 一月金額
    /// </summary>
    public double? SalaryJan { get; set; }

    /// <summary>
    /// 二月金額
    /// </summary>
    public double? SalaryFeb { get; set; }

    /// <summary>
    /// 三月金額
    /// </summary>
    public double? SalaryMar { get; set; }

    /// <summary>
    /// 四月金額
    /// </summary>
    public double? SalaryApr { get; set; }

    /// <summary>
    /// 五月金額
    /// </summary>
    public double? SalaryMay { get; set; }

    /// <summary>
    /// 六月金額
    /// </summary>
    public double? SalaryJun { get; set; }

    /// <summary>
    /// 七月金額
    /// </summary>
    public double? SalaryJul { get; set; }

    /// <summary>
    /// 八月金額
    /// </summary>
    public double? SalaryAug { get; set; }

    /// <summary>
    /// 九月金額
    /// </summary>
    public double? SalarySep { get; set; }

    /// <summary>
    /// 十月金額
    /// </summary>
    public double? SalaryOct { get; set; }

    /// <summary>
    /// 十一月金額
    /// </summary>
    public double? SalaryNov { get; set; }

    /// <summary>
    /// 十二月金額
    /// </summary>
    public double? SalaryDec { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpHealthMember? EmpHealthMember { get; set; }
}
