using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpHealthParttime
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 付款日期
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    /// 所得年份
    /// </summary>
    public string IncomeYear { get; set; } = null!;

    /// <summary>
    /// 發薪淨額
    /// </summary>
    public double ClearSalary { get; set; }

    /// <summary>
    /// 補充保費
    /// </summary>
    public double Salary { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;
}
