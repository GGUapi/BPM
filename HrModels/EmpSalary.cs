using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSalary
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string? FormNo { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 薪資項目代碼
    /// </summary>
    public int SalaryItemId { get; set; }

    /// <summary>
    /// 薪資
    /// </summary>
    public double Salary { get; set; }

    /// <summary>
    /// 薪資項目
    /// </summary>
    public string? SalaryItem { get; set; }

    /// <summary>
    /// 直接人員間接人員
    /// </summary>
    public string? Dlidl { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int? RealDeptId { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int? CostId { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 薪資類別代碼
    /// </summary>
    public int? SalaryTypeId { get; set; }

    /// <summary>
    /// 計算公式
    /// </summary>
    public string? CalFormula { get; set; }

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

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int? JobTitleId { get; set; }

    /// <summary>
    /// 職務代碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 職等代碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 職級代碼
    /// </summary>
    public int? PositionId { get; set; }

    /// <summary>
    /// 雇用別代碼
    /// </summary>
    public int? HireId { get; set; }

    /// <summary>
    /// 員工別代碼
    /// </summary>
    public int? EmpTypeId { get; set; }

    /// <summary>
    /// 發薪幣別
    /// </summary>
    public int PayCurrencyId { get; set; }

    /// <summary>
    /// 發薪金額
    /// </summary>
    public double PaySalary { get; set; }

    /// <summary>
    /// 匯率
    /// </summary>
    public double ExchangeRate { get; set; }

    /// <summary>
    /// 異動原因
    /// </summary>
    public string? ChangeReason { get; set; }

    public virtual Cost? Cost { get; set; }

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpType? EmpType { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual Hire? Hire { get; set; }

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Currency PayCurrency { get; set; } = null!;

    public virtual Position? Position { get; set; }

    public virtual Dept? RealDept { get; set; }

    public virtual SalaryItem SalaryItemNavigation { get; set; } = null!;

    public virtual SalaryType? SalaryType { get; set; }

    public virtual User? UpdateUser { get; set; }
}
