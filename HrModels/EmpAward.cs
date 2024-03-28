using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpAward
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 公司別識別碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 獎懲識別碼
    /// </summary>
    public int AwardId { get; set; }

    /// <summary>
    /// 獎懲日期
    /// </summary>
    public string AwardDate { get; set; } = null!;

    /// <summary>
    /// 獎懲區分
    /// </summary>
    public int Kind { get; set; }

    /// <summary>
    /// 發文編號(檔案代碼)
    /// </summary>
    public string FileNum { get; set; } = null!;

    /// <summary>
    /// 獎懲條文類別
    /// </summary>
    public int FileType { get; set; }

    /// <summary>
    /// 條
    /// </summary>
    public string? Twig { get; set; }

    /// <summary>
    /// 款
    /// </summary>
    public string? Item { get; set; }

    /// <summary>
    /// 款
    /// </summary>
    public string? Clause { get; set; }

    /// <summary>
    /// 項
    /// </summary>
    public int Award { get; set; }

    /// <summary>
    /// 次數
    /// </summary>
    public int Num { get; set; }

    /// <summary>
    /// 獎懲內容(一)
    /// </summary>
    public string? Content1 { get; set; }

    /// <summary>
    /// 獎懲內容(二)
    /// </summary>
    public string? Content2 { get; set; }

    /// <summary>
    /// 獎懲事由(一)
    /// </summary>
    public string? Reason1 { get; set; }

    /// <summary>
    /// 獎懲事由(二)
    /// </summary>
    public string? Reason2 { get; set; }

    /// <summary>
    /// 獎懲事由說明
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// 年度
    /// </summary>
    public string? Year { get; set; }

    /// <summary>
    /// 機關
    /// </summary>
    public string? Organ { get; set; }

    /// <summary>
    /// 核定文號
    /// </summary>
    public string? ApprovedNumber { get; set; }

    /// <summary>
    /// 法令依據
    /// </summary>
    public string? Decree { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Award AwardNavigation { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
