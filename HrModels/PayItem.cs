using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PayItem
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 薪資項目名稱
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 週期
    /// </summary>
    public string? SalaryItemCycle { get; set; }

    /// <summary>
    /// 給付方式
    /// </summary>
    public string? PayWay { get; set; }

    /// <summary>
    /// 給付金額
    /// </summary>
    public int? PayAmount { get; set; }

    /// <summary>
    /// 薪資項目類別
    /// </summary>
    public string? SalaryItemType { get; set; }

    /// <summary>
    /// 加減項
    /// </summary>
    public string? Operator { get; set; }

    /// <summary>
    /// 薪資基礎
    /// </summary>
    public bool? SalaryBase { get; set; }

    /// <summary>
    /// 加班基礎
    /// </summary>
    public bool? OvertimeBase { get; set; }

    /// <summary>
    /// 請假基礎
    /// </summary>
    public bool? AbsentBase { get; set; }

    /// <summary>
    /// 勞保基礎
    /// </summary>
    public bool? LaborBase { get; set; }

    /// <summary>
    /// 健保基礎
    /// </summary>
    public bool? HealthBase { get; set; }

    /// <summary>
    /// 退休金基礎
    /// </summary>
    public bool? RetireBase { get; set; }

    /// <summary>
    /// 福利金基礎
    /// </summary>
    public bool? WelfareBase { get; set; }

    /// <summary>
    /// 年終獎金基礎
    /// </summary>
    public bool? YearBase { get; set; }

    /// <summary>
    /// 健保補充保費基礎
    /// </summary>
    public bool? HealthAddBase { get; set; }

    /// <summary>
    /// 經濟部報表歸屬(y:經常性/n:非經常性/o:加班費/e:非薪資)
    /// </summary>
    public string? ReportType { get; set; }

    /// <summary>
    /// 扣繳率
    /// </summary>
    public double? TaxRate { get; set; }

    /// <summary>
    /// 公式
    /// </summary>
    public string? Formula { get; set; }

    /// <summary>
    /// 計算公式
    /// </summary>
    public string? CalFormula { get; set; }

    /// <summary>
    /// 計算小數位數
    /// </summary>
    public int? Scale { get; set; }

    /// <summary>
    /// 薪資項目群組
    /// </summary>
    public int? SalaryItemGroupId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual SalaryItem SalaryItem { get; set; } = null!;

    public virtual SalaryItemGroup? SalaryItemGroup { get; set; }
}
