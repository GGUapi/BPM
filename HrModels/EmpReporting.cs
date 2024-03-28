using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpReporting
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 公司代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 員工編號
    /// </summary>
    public string? EmpId { get; set; }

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
    public string? MoeaEmpType { get; set; }

    /// <summary>
    /// 經濟部快報受雇分類
    /// </summary>
    public string? MoeaHireType { get; set; }

    /// <summary>
    /// 特殊身分註記
    /// </summary>
    public string? SpecialIdentity { get; set; }

    /// <summary>
    /// 外藉身分註記   本人：Y  外籍配偶(含港澳配偶)：1 大陸配偶：2
    /// </summary>
    public string? ForeignType { get; set; }

    /// <summary>
    /// 是否為輪班人員(0=否/1=是)
    /// </summary>
    public bool IsShift { get; set; }

    /// <summary>
    /// 是否為公保人員
    /// </summary>
    public bool GovEmp { get; set; }

    /// <summary>
    /// 公保加保日期
    /// </summary>
    public DateTime? GovInsureDate { get; set; }

    /// <summary>
    /// 名
    /// </summary>
    public string? EmpFirstName { get; set; }

    /// <summary>
    /// 姓
    /// </summary>
    public string? EmpLastName { get; set; }

    /// <summary>
    /// 英文名
    /// </summary>
    public string? EmpFirstNameEn { get; set; }

    /// <summary>
    /// 英文姓
    /// </summary>
    public string? EmpLastNameEn { get; set; }

    /// <summary>
    /// 最後現職日期
    /// </summary>
    public DateTime? PresentDate { get; set; }

    /// <summary>
    /// 屆退日期
    /// </summary>
    public DateTime? RetireDate { get; set; }

    /// <summary>
    /// 公務人員屆退日期
    /// </summary>
    public DateTime? GovEmpRetireDate { get; set; }

    /// <summary>
    /// 身心障礙類別
    /// </summary>
    public int? DisabilityId { get; set; }

    /// <summary>
    /// 身心障礙等級(1=極重度/2=重度/3=中度/4=輕度)
    /// </summary>
    public int? DisabilityLevel { get; set; }

    /// <summary>
    /// 原住民身分(0=非原住民族/1=平地民族/2=山地民族)
    /// </summary>
    public int? AboriginesCode { get; set; }

    /// <summary>
    /// 原住民族別
    /// </summary>
    public int? AboriginesId { get; set; }

    /// <summary>
    /// 列印順序
    /// </summary>
    public int? PrintSort { get; set; }

    /// <summary>
    /// 兵役年資
    /// </summary>
    public decimal? MilitaryYear { get; set; }

    /// <summary>
    /// 任公職年資
    /// </summary>
    public decimal? GovEmpYear { get; set; }

    /// <summary>
    /// 舊制退休年資
    /// </summary>
    public decimal? GovRetireYear { get; set; }

    /// <summary>
    /// AD帳號
    /// </summary>
    public string? AdAccount { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    /// <summary>
    /// 來源
    /// </summary>
    public string? ReportSource { get; set; }

    /// <summary>
    /// 通知狀態
    /// </summary>
    public bool NotifyStatus { get; set; }

    /// <summary>
    /// 報到狀態(0=未報到/1=已報到/2=放棄報到)
    /// </summary>
    public int OnBoardStatus { get; set; }

    public virtual Aborigine? Aborigines { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Cost Cost { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;

    public virtual Disability? Disability { get; set; }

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

    public virtual WorkLocation? WorkLocation { get; set; }
}
