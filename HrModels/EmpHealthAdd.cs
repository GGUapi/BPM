using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpHealthAdd
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 減免投保金額倍數
    /// </summary>
    public double Multiple { get; set; }

    /// <summary>
    /// 個人提撥率
    /// </summary>
    public double PersonalRate { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public double PersonalMoney { get; set; }

    /// <summary>
    /// 薪資總額
    /// </summary>
    public double TotalSalary { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    /// <summary>
    /// 個人薪資
    /// </summary>
    public double PersonalSalary { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 給付日期
    /// </summary>
    public DateTime? PayDate { get; set; }

    /// <summary>
    /// 所得年度
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 薪資
    /// </summary>
    public double Salary { get; set; }

    public double InsureMoney { get; set; }

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
