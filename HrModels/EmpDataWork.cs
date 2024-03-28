using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDataWork
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    public int EmpDataId { get; set; }

    public DateTime ExcuteDate { get; set; }

    public string ChangeFunction { get; set; } = null!;

    public int? EmpChangeId { get; set; }

    public string? EmpChangeType { get; set; }

    /// <summary>
    /// 公司代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 員工編號
    /// </summary>
    public string EmpId { get; set; } = null!;

    /// <summary>
    /// 姓名
    /// </summary>
    public string EmpName { get; set; } = null!;

    /// <summary>
    /// 英文名
    /// </summary>
    public string? EmpNameEn { get; set; }

    /// <summary>
    /// 身分證字號(居留證號)
    /// </summary>
    public string Idnumber { get; set; } = null!;

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime Birthday { get; set; }

    /// <summary>
    /// 部門代碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 護照號碼
    /// </summary>
    public string? PostId { get; set; }

    /// <summary>
    /// 護照姓名
    /// </summary>
    public string? PassportName { get; set; }

    /// <summary>
    /// 稅籍編碼
    /// </summary>
    public string? TaxId { get; set; }

    /// <summary>
    /// 員工別代碼
    /// </summary>
    public int? EmpTypeId { get; set; }

    /// <summary>
    /// 薪資報表歸屬單位
    /// </summary>
    public int? SalaryReportDeptId { get; set; }

    /// <summary>
    /// 雇用別代碼
    /// </summary>
    public int HireId { get; set; }

    /// <summary>
    /// 費用別代碼
    /// </summary>
    public int CostId { get; set; }

    /// <summary>
    /// 健康狀況
    /// </summary>
    public string? Health { get; set; }

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public int NationId { get; set; }

    /// <summary>
    /// 居留滿183天
    /// </summary>
    public bool F183 { get; set; }

    /// <summary>
    /// 職缺媒合
    /// </summary>
    public bool Match { get; set; }

    /// <summary>
    /// 工作地點代碼
    /// </summary>
    public int? WorkLocationId { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    public string Sex { get; set; } = null!;

    /// <summary>
    /// 職稱代碼
    /// </summary>
    public int? JobTitleId { get; set; }

    /// <summary>
    /// 婚姻狀況(true:已婚)
    /// </summary>
    public bool Married { get; set; }

    /// <summary>
    /// 外派職稱
    /// </summary>
    public int? OutJobTitleId { get; set; }

    /// <summary>
    /// 撫養人數
    /// </summary>
    public int? BringNumber { get; set; }

    /// <summary>
    /// 職級代碼
    /// </summary>
    public int? PositionId { get; set; }

    /// <summary>
    /// 血型
    /// </summary>
    public string? Blood { get; set; }

    /// <summary>
    /// 職等代碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 緊急聯絡人
    /// </summary>
    public string? EmergencyName { get; set; }

    /// <summary>
    /// 緊急聯絡人電話
    /// </summary>
    public string? EmergencyPhone { get; set; }

    /// <summary>
    /// 職務代碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 服役別代碼
    /// </summary>
    public int? MilitaryId { get; set; }

    /// <summary>
    /// 手機
    /// </summary>
    public string? Mobile { get; set; }

    /// <summary>
    /// 電話
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 介紹人代碼
    /// </summary>
    public int? IntroducerId { get; set; }

    public string? Introducer { get; set; }

    /// <summary>
    /// 戶籍電話
    /// </summary>
    public string? RegisterTel { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 戶籍地址
    /// </summary>
    public string? RegisterAddress { get; set; }

    /// <summary>
    /// 個人Email
    /// </summary>
    public string? PersonalEmail { get; set; }

    /// <summary>
    /// 公司Email
    /// </summary>
    public string? CompanyEmail { get; set; }

    /// <summary>
    /// 到職日
    /// </summary>
    public DateTime AssumeDate { get; set; }

    /// <summary>
    /// 離職日
    /// </summary>
    public DateTime? LeaveDate { get; set; }

    /// <summary>
    /// 年資起算日
    /// </summary>
    public DateTime HistoryDate { get; set; }

    /// <summary>
    /// 試用期滿日
    /// </summary>
    public DateTime? TrailDate { get; set; }

    /// <summary>
    /// End Salary
    /// </summary>
    public bool? EndSalary { get; set; }

    /// <summary>
    /// 永不錄用註記
    /// </summary>
    public bool? NeverHireFlag { get; set; }

    /// <summary>
    /// 員工圖檔路徑
    /// </summary>
    public string? EmpPicPath { get; set; }

    /// <summary>
    /// 緊急連絡人地址
    /// </summary>
    public string? EmergencyAddress { get; set; }

    /// <summary>
    /// 緊急連絡人關係
    /// </summary>
    public string? EmergencyRelation { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 本國人true
    /// </summary>
    public bool NationType { get; set; }

    /// <summary>
    /// 薪資角色ID
    /// </summary>
    public int? SalaryRoleId { get; set; }

    /// <summary>
    /// 經濟部快報職工類別
    /// </summary>
    public string? MoeaempType { get; set; }

    /// <summary>
    /// 經濟部快報受雇分類
    /// </summary>
    public string? MoeahireType { get; set; }

    /// <summary>
    /// 特殊身分註記
    /// </summary>
    public string? SpecialIdentity { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreateUserId { get; set; }

    /// <summary>
    /// 外藉身分註記   本人：Y  外籍配偶(含港澳配偶)：1 大陸配偶：2
    /// </summary>
    public string? ForeignType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Cost Cost { get; set; } = null!;

    public virtual User? CreateUser { get; set; }

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpChange? EmpChange { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual EmpType? EmpType { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual Hire Hire { get; set; } = null!;

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Military? Military { get; set; }

    public virtual Nation Nation { get; set; } = null!;

    public virtual JobTitle? OutJobTitle { get; set; }

    public virtual Position? Position { get; set; }

    public virtual Dept? SalaryReportDept { get; set; }

    public virtual SalaryRole? SalaryRole { get; set; }

    public virtual User? UpdateUser { get; set; }

    public virtual WorkLocation? WorkLocation { get; set; }
}
