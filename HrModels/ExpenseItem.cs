using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class ExpenseItem
{
    public int Id { get; set; }

    /// <summary>
    /// 費用項目代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 費用項目名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 會計科目
    /// </summary>
    public string? Glaccount { get; set; }

    /// <summary>
    /// 會計科目名稱
    /// </summary>
    public string? Glname { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司代碼
    /// </summary>
    public string? CompanyCode { get; set; }
}
