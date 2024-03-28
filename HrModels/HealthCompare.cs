using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class HealthCompare
{
    public int Id { get; set; }

    /// <summary>
    /// 健保投保年月
    /// </summary>
    public string? HealthYearMonth { get; set; }

    /// <summary>
    /// 健保投保單位代碼
    /// </summary>
    public string? HealthNo { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public string? Sort { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double? Insure { get; set; }

    /// <summary>
    /// 身分證字號
    /// </summary>
    public string? Idnumber { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 身份別
    /// </summary>
    public string? IdentityType { get; set; }

    /// <summary>
    /// 異動別
    /// </summary>
    public string? TransMark { get; set; }

    /// <summary>
    /// 計費註記
    /// </summary>
    public string? CostMark { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public double? PersonalMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double? CompanyMoney { get; set; }

    /// <summary>
    /// 本月保費(合計) 
    /// </summary>
    public double? HealthMoney { get; set; }

    /// <summary>
    /// 追溯異動
    /// </summary>
    public string? AddChange { get; set; }

    /// <summary>
    /// 起始年月
    /// </summary>
    public string? CareerBeginYearMonth { get; set; }

    /// <summary>
    /// 計費年月
    /// </summary>
    public string? PayYearMonth { get; set; }

    /// <summary>
    /// 追溯更調保費(自付)
    /// </summary>
    public double? AddPersonalMoney { get; set; }

    /// <summary>
    /// 追溯更調保費(單位負擔)
    /// </summary>
    public double? AddCompanyMoney { get; set; }

    /// <summary>
    /// 追溯更調保費(合計)
    /// </summary>
    public double? AddMoney { get; set; }

    /// <summary>
    /// 自付保費合計
    /// </summary>
    public double? AddHealthMoney { get; set; }

    /// <summary>
    /// 被保險人長姓名註記
    /// </summary>
    public string? EmpNameMark { get; set; }

    /// <summary>
    /// 員工姓名
    /// </summary>
    public string? EmpName { get; set; }

    /// <summary>
    /// 眷屬長姓名註記   
    /// </summary>
    public string? MemberNameMark { get; set; }

    /// <summary>
    /// 成員姓名
    /// </summary>
    public string? MemberName { get; set; }

    /// <summary>
    /// 眷屬數
    /// </summary>
    public int? MemNum { get; set; }

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
