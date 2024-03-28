using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class CompanyHealthAdd
{
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 年度
    /// </summary>
    public string Year { get; set; } = null!;

    /// <summary>
    /// 月份
    /// </summary>
    public string Month { get; set; } = null!;

    /// <summary>
    /// 公司提撥率
    /// </summary>
    public double CompanyRate { get; set; }

    /// <summary>
    /// 應稅金額
    /// </summary>
    public double TaxMoney { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double InsureMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double CompanyMoney { get; set; }

    /// <summary>
    /// 投保來源
    /// </summary>
    public string InsureSource { get; set; } = null!;

    /// <summary>
    /// 兼職所得
    /// </summary>
    public double PartTimeSalary { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int CreateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;
}
