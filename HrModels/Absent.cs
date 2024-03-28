using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Absent
{
    public int Id { get; set; }

    /// <summary>
    /// 假別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 假別名稱
    /// </summary>
    public string Name { get; set; } = null!;

    public string? AbsentNameEn { get; set; }

    /// <summary>
    /// 最小計算數
    /// </summary>
    public double MinNumber { get; set; }

    /// <summary>
    /// 標準可用數
    /// </summary>
    public int? StandardNumber { get; set; }

    /// <summary>
    /// 計算單位數
    /// </summary>
    public int CalculatedNumber { get; set; }

    /// <summary>
    /// 單位
    /// </summary>
    public string Unit { get; set; } = null!;

    /// <summary>
    /// 給薪比率
    /// </summary>
    public double SalaryRate { get; set; }

    /// <summary>
    /// 申請天數
    /// </summary>
    public int ApplyDays { get; set; }

    /// <summary>
    /// 核發全勤
    /// </summary>
    public bool NonLeave { get; set; }

    /// <summary>
    /// 若為true則顯示依年資計算
    /// </summary>
    public bool YearCalWayFlag { get; set; }

    /// <summary>
    /// 年資計算方式
    /// </summary>
    public string? YearCalWay { get; set; }

    public bool CanOverdraft { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 適用性別(A:所有/M:男性/F:女性)
    /// </summary>
    public string Gender { get; set; } = null!;

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 新進預設true
    /// </summary>
    public bool NewDefault { get; set; }

    /// <summary>
    /// 包含例假日
    /// </summary>
    public bool Holidays { get; set; }

    /// <summary>
    /// 免計天數
    /// </summary>
    public int? RelieveDays { get; set; }

    /// <summary>
    /// 母假別
    /// </summary>
    public int? ParentAbsentId { get; set; }

    /// <summary>
    /// 簽核層級1(配合EIP加簽功能使用，)
    /// </summary>
    public int? SignatureLevel1 { get; set; }

    /// <summary>
    /// 簽核層級2(配合EIP加簽功能使用)
    /// </summary>
    public int? SignatureLevel2 { get; set; }

    /// <summary>
    /// 簽核層級3(配合EIP加簽功能使用)
    /// </summary>
    public int? SignatureLevel3 { get; set; }

    /// <summary>
    /// 停用
    /// </summary>
    public string? YearCntWay { get; set; }

    /// <summary>
    /// 給假數進位單位:日/時/假扣單位
    /// </summary>
    public string? YearRoundWay { get; set; }

    /// <summary>
    /// 給假數進位方式
    /// </summary>
    public string? YearCarryWay { get; set; }

    public virtual ICollection<AbsentYearGrade> AbsentYearGrades { get; set; } = new List<AbsentYearGrade>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DutyResult> DutyResults { get; set; } = new List<DutyResult>();

    public virtual ICollection<EmpAbsentRelay> EmpAbsentRelays { get; set; } = new List<EmpAbsentRelay>();

    public virtual ICollection<EmpAbsent> EmpAbsents { get; set; } = new List<EmpAbsent>();

    public virtual ICollection<EmpHoliday> EmpHolidays { get; set; } = new List<EmpHoliday>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<EmpWriteOffAbsent> EmpWriteOffAbsents { get; set; } = new List<EmpWriteOffAbsent>();

    public virtual ICollection<Absent> InverseParentAbsent { get; set; } = new List<Absent>();

    public virtual Absent? ParentAbsent { get; set; }

    public virtual ICollection<SpecialLeave> SpecialLeaves { get; set; } = new List<SpecialLeave>();
}
