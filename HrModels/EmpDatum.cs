using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDatum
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
    /// 職等代碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 官等(委任=1/薦任=2/簡任=3)
    /// </summary>
    public int? OfficialRank { get; set; }

    /// <summary>
    /// 職務代碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 服役別代碼
    /// </summary>
    public int? MilitaryId { get; set; }

    /// <summary>
    /// 公司Email
    /// </summary>
    public string? CompanyEmail { get; set; }

    /// <summary>
    /// 公司分機號碼
    /// </summary>
    public string? ExtensionNumber { get; set; }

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
    /// 是否為公保人員(公務人員)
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
    /// 官職等Id
    /// </summary>
    public int? GovGradeId { get; set; }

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

    public virtual Aborigine? Aborigines { get; set; }

    public virtual ICollection<BonusExclude> BonusExcludes { get; set; } = new List<BonusExclude>();

    public virtual ICollection<CasualForm> CasualForms { get; set; } = new List<CasualForm>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyInsure> CompanyInsures { get; set; } = new List<CompanyInsure>();

    public virtual Cost Cost { get; set; } = null!;

    public virtual ICollection<DeliveryRecord> DeliveryRecords { get; set; } = new List<DeliveryRecord>();

    public virtual Dept Dept { get; set; } = null!;

    public virtual ICollection<DeptChange> DeptChangeApplyUserEsses { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptChange> DeptChangeManagerEmpData { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptChange> DeptChangeNewManagerEmpData { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptJobDutyOfEmployee> DeptJobDutyOfEmployees { get; set; } = new List<DeptJobDutyOfEmployee>();

    public virtual ICollection<Dept> Depts { get; set; } = new List<Dept>();

    public virtual Disability? Disability { get; set; }

    public virtual ICollection<DutyCard> DutyCardApplyEmpData { get; set; } = new List<DutyCard>();

    public virtual ICollection<DutyCard> DutyCardEmpData { get; set; } = new List<DutyCard>();

    public virtual ICollection<DutyCardRelay> DutyCardRelayApplyEmpData { get; set; } = new List<DutyCardRelay>();

    public virtual ICollection<DutyCardRelay> DutyCardRelayEmpData { get; set; } = new List<DutyCardRelay>();

    public virtual ICollection<DutyMonthCycle> DutyMonthCycles { get; set; } = new List<DutyMonthCycle>();

    public virtual ICollection<DutyMonthResult> DutyMonthResults { get; set; } = new List<DutyMonthResult>();

    public virtual ICollection<DutyRecord> DutyRecords { get; set; } = new List<DutyRecord>();

    public virtual ICollection<DutyResult> DutyResults { get; set; } = new List<DutyResult>();

    public virtual ICollection<EmpAbsent> EmpAbsentAgentEmpData { get; set; } = new List<EmpAbsent>();

    public virtual ICollection<EmpAbsent> EmpAbsentApplyEmpData { get; set; } = new List<EmpAbsent>();

    public virtual ICollection<EmpAbsent> EmpAbsentEmpData { get; set; } = new List<EmpAbsent>();

    public virtual ICollection<EmpAbsentRelay> EmpAbsentRelayAgentEmpData { get; set; } = new List<EmpAbsentRelay>();

    public virtual ICollection<EmpAbsentRelay> EmpAbsentRelayApplyEmpData { get; set; } = new List<EmpAbsentRelay>();

    public virtual ICollection<EmpAbsentRelay> EmpAbsentRelayEmpData { get; set; } = new List<EmpAbsentRelay>();

    public virtual ICollection<EmpAbsentSignStep> EmpAbsentSignSteps { get; set; } = new List<EmpAbsentSignStep>();

    public virtual ICollection<EmpAllowance> EmpAllowances { get; set; } = new List<EmpAllowance>();

    public virtual ICollection<EmpAward> EmpAwards { get; set; } = new List<EmpAward>();

    public virtual ICollection<EmpBank> EmpBanks { get; set; } = new List<EmpBank>();

    public virtual ICollection<EmpBonu> EmpBonus { get; set; } = new List<EmpBonu>();

    public virtual ICollection<EmpCareer> EmpCareers { get; set; } = new List<EmpCareer>();

    public virtual ICollection<EmpChange> EmpChanges { get; set; } = new List<EmpChange>();

    public virtual ICollection<EmpClassChange> EmpClassChanges { get; set; } = new List<EmpClassChange>();

    public virtual ICollection<EmpContract> EmpContracts { get; set; } = new List<EmpContract>();

    public virtual ICollection<EmpCostCenter> EmpCostCenters { get; set; } = new List<EmpCostCenter>();

    public virtual EmpDataPersonal? EmpDataPersonal { get; set; }

    public virtual EmpDataPhoto? EmpDataPhoto { get; set; }

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDoor> EmpDoors { get; set; } = new List<EmpDoor>();

    public virtual ICollection<EmpDutyCard> EmpDutyCards { get; set; } = new List<EmpDutyCard>();

    public virtual ICollection<EmpEducation> EmpEducations { get; set; } = new List<EmpEducation>();

    public virtual ICollection<EmpEnforceDatum> EmpEnforceData { get; set; } = new List<EmpEnforceDatum>();

    public virtual ICollection<EmpEnforceDetail> EmpEnforceDetails { get; set; } = new List<EmpEnforceDetail>();

    public virtual EmpEnforcelimit? EmpEnforcelimit { get; set; }

    public virtual ICollection<EmpEnforce> EmpEnforces { get; set; } = new List<EmpEnforce>();

    public virtual ICollection<EmpGeneralHoliday> EmpGeneralHolidays { get; set; } = new List<EmpGeneralHoliday>();

    public virtual ICollection<EmpGroup> EmpGroups { get; set; } = new List<EmpGroup>();

    public virtual ICollection<EmpGuarantee> EmpGuarantees { get; set; } = new List<EmpGuarantee>();

    public virtual ICollection<EmpHealthAdd> EmpHealthAdds { get; set; } = new List<EmpHealthAdd>();

    public virtual ICollection<EmpHealthMember> EmpHealthMembers { get; set; } = new List<EmpHealthMember>();

    public virtual ICollection<EmpHealthParttime> EmpHealthParttimes { get; set; } = new List<EmpHealthParttime>();

    public virtual ICollection<EmpHealthYear> EmpHealthYears { get; set; } = new List<EmpHealthYear>();

    public virtual ICollection<EmpHealth> EmpHealths { get; set; } = new List<EmpHealth>();

    public virtual ICollection<EmpHoliday> EmpHolidays { get; set; } = new List<EmpHoliday>();

    public virtual ICollection<EmpInsureCostAdjust> EmpInsureCostAdjusts { get; set; } = new List<EmpInsureCostAdjust>();

    public virtual ICollection<EmpJobAssume> EmpJobAssumes { get; set; } = new List<EmpJobAssume>();

    public virtual ICollection<EmpJobExp> EmpJobExps { get; set; } = new List<EmpJobExp>();

    public virtual ICollection<EmpLabor> EmpLabors { get; set; } = new List<EmpLabor>();

    public virtual ICollection<EmpLangCertificate> EmpLangCertificates { get; set; } = new List<EmpLangCertificate>();

    public virtual ICollection<EmpLang> EmpLangs { get; set; } = new List<EmpLang>();

    public virtual EmpLayoff? EmpLayoff { get; set; }

    public virtual ICollection<EmpLicense> EmpLicenses { get; set; } = new List<EmpLicense>();

    public virtual ICollection<EmpMember> EmpMembers { get; set; } = new List<EmpMember>();

    public virtual EmpMilitary? EmpMilitary { get; set; }

    public virtual ICollection<EmpMonthWork> EmpMonthWorks { get; set; } = new List<EmpMonthWork>();

    public virtual ICollection<EmpOvertime> EmpOvertimeApplyEmpData { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpOvertime> EmpOvertimeEmpData { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelayApplyEmpData { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelayEmpData { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpPfRecord> EmpPfRecords { get; set; } = new List<EmpPfRecord>();

    public virtual ICollection<EmpPfScale> EmpPfScales { get; set; } = new List<EmpPfScale>();

    public virtual ICollection<EmpProjectCost> EmpProjectCosts { get; set; } = new List<EmpProjectCost>();

    public virtual ICollection<EmpProject> EmpProjects { get; set; } = new List<EmpProject>();

    public virtual ICollection<EmpRestRewardDetail> EmpRestRewardDetails { get; set; } = new List<EmpRestRewardDetail>();

    public virtual EmpRetire? EmpRetire { get; set; }

    public virtual ICollection<EmpRetirement> EmpRetirements { get; set; } = new List<EmpRetirement>();

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<EmpScheduleTime> EmpScheduleTimes { get; set; } = new List<EmpScheduleTime>();

    public virtual ICollection<EmpSchedule> EmpSchedules { get; set; } = new List<EmpSchedule>();

    public virtual ICollection<EmpSend> EmpSends { get; set; } = new List<EmpSend>();

    public virtual ICollection<EmpSocialDetail> EmpSocialDetails { get; set; } = new List<EmpSocialDetail>();

    public virtual ICollection<EmpSocial> EmpSocials { get; set; } = new List<EmpSocial>();

    public virtual ICollection<EmpStayBack> EmpStayBacks { get; set; } = new List<EmpStayBack>();

    public virtual ICollection<EmpTradeUnion> EmpTradeUnions { get; set; } = new List<EmpTradeUnion>();

    public virtual ICollection<EmpTraining> EmpTrainings { get; set; } = new List<EmpTraining>();

    public virtual ICollection<EmpTransfer> EmpTransfers { get; set; } = new List<EmpTransfer>();

    public virtual EmpType? EmpType { get; set; }

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjusts { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetails { get; set; } = new List<EmpWriteOffAbsentDetail>();

    public virtual ICollection<FollowDatum> FollowData { get; set; } = new List<FollowDatum>();

    public virtual GovGrade? GovGrade { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual ICollection<HeadCount> HeadCounts { get; set; } = new List<HeadCount>();

    public virtual ICollection<HealthAdd> HealthAdds { get; set; } = new List<HealthAdd>();

    public virtual ICollection<HealthRateWork> HealthRateWorkCreateUsers { get; set; } = new List<HealthRateWork>();

    public virtual ICollection<HealthRateWork> HealthRateWorkUpdateUsers { get; set; } = new List<HealthRateWork>();

    public virtual Hire Hire { get; set; } = null!;

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjusts { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPeople { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<InsureCompare> InsureCompares { get; set; } = new List<InsureCompare>();

    public virtual ICollection<InterviewDatum> InterviewData { get; set; } = new List<InterviewDatum>();

    public virtual ICollection<InterviewRecord> InterviewRecords { get; set; } = new List<InterviewRecord>();

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual ICollection<LeaveRewardDetail> LeaveRewardDetails { get; set; } = new List<LeaveRewardDetail>();

    public virtual Military? Military { get; set; }

    public virtual Nation Nation { get; set; } = null!;

    public virtual ICollection<NotificationEmailRecipient> NotificationEmailRecipients { get; set; } = new List<NotificationEmailRecipient>();

    public virtual JobTitle? OutJobTitle { get; set; }

    public virtual ICollection<PayNoPay> PayNoPays { get; set; } = new List<PayNoPay>();

    public virtual ICollection<PerfectAttDetail> PerfectAttDetails { get; set; } = new List<PerfectAttDetail>();

    public virtual Position? Position { get; set; }

    public virtual ICollection<ProjectExperience> ProjectExperiences { get; set; } = new List<ProjectExperience>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<PromotionEmp> PromotionEmps { get; set; } = new List<PromotionEmp>();

    public virtual ICollection<RecruitDatum> RecruitData { get; set; } = new List<RecruitDatum>();

    public virtual ICollection<RestRewardDetail> RestRewardDetails { get; set; } = new List<RestRewardDetail>();

    public virtual ICollection<SalaryCheckWork> SalaryCheckWorks { get; set; } = new List<SalaryCheckWork>();

    public virtual ICollection<SalaryCheck> SalaryChecks { get; set; } = new List<SalaryCheck>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<SalaryPay> SalaryPays { get; set; } = new List<SalaryPay>();

    public virtual Dept? SalaryReportDept { get; set; }

    public virtual SalaryRole? SalaryRole { get; set; }

    public virtual ICollection<ScheduleUploadLog> ScheduleUploadLogs { get; set; } = new List<ScheduleUploadLog>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual ICollection<TrialEvaluationRecord> TrialEvaluationRecordCounselorEmpData { get; set; } = new List<TrialEvaluationRecord>();

    public virtual ICollection<TrialEvaluationRecord> TrialEvaluationRecordEmpData { get; set; } = new List<TrialEvaluationRecord>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTrans { get; set; } = new List<WelfareTaxTran>();

    public virtual WorkLocation? WorkLocation { get; set; }

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
