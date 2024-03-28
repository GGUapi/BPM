using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Company
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    /// <summary>
    /// 公司名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 上層公司代碼
    /// </summary>
    public int? ParentCompanyId { get; set; }

    /// <summary>
    /// 是否為總公司
    /// </summary>
    public bool MainFlag { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 薪資月結日期
    /// </summary>
    public DateTime CountStatement { get; set; }

    /// <summary>
    /// 考勤月結日期
    /// </summary>
    public DateTime DutyStatement { get; set; }

    /// <summary>
    /// 加班月結日期
    /// </summary>
    public DateTime OverStatement { get; set; }

    /// <summary>
    /// 計薪中人數
    /// </summary>
    public int CountNumber { get; set; }

    public virtual ICollection<Aborigine> Aborigines { get; set; } = new List<Aborigine>();

    public virtual ICollection<Absent> Absents { get; set; } = new List<Absent>();

    public virtual ICollection<AcctCode> AcctCodes { get; set; } = new List<AcctCode>();

    public virtual ICollection<Award> Awards { get; set; } = new List<Award>();

    public virtual ICollection<Bank> Banks { get; set; } = new List<Bank>();

    public virtual ICollection<BatchSchedule> BatchSchedules { get; set; } = new List<BatchSchedule>();

    public virtual ICollection<BonusType> BonusTypes { get; set; } = new List<BonusType>();

    public virtual ICollection<CasualCycle> CasualCycles { get; set; } = new List<CasualCycle>();

    public virtual ICollection<ClassCategory> ClassCategories { get; set; } = new List<ClassCategory>();

    public virtual ICollection<ClassGroup> ClassGroups { get; set; } = new List<ClassGroup>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual CompanyDatum? CompanyDatum { get; set; }

    public virtual ICollection<CompanyEmpAmount> CompanyEmpAmounts { get; set; } = new List<CompanyEmpAmount>();

    public virtual ICollection<CompanyHealthAdd> CompanyHealthAdds { get; set; } = new List<CompanyHealthAdd>();

    public virtual ICollection<CompanyInsure> CompanyInsures { get; set; } = new List<CompanyInsure>();

    public virtual ICollection<CompanyUser> CompanyUsers { get; set; } = new List<CompanyUser>();

    public virtual ICollection<Competency> Competencies { get; set; } = new List<Competency>();

    public virtual ICollection<CompetencyGroup> CompetencyGroups { get; set; } = new List<CompetencyGroup>();

    public virtual ICollection<CompetencyLevel> CompetencyLevels { get; set; } = new List<CompetencyLevel>();

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<CostCenterStd> CostCenterStds { get; set; } = new List<CostCenterStd>();

    public virtual ICollection<Cost> Costs { get; set; } = new List<Cost>();

    public virtual ICollection<Currency> Currencies { get; set; } = new List<Currency>();

    public virtual ICollection<DeliveryObject> DeliveryObjects { get; set; } = new List<DeliveryObject>();

    public virtual ICollection<DeptChange> DeptChanges { get; set; } = new List<DeptChange>();

    public virtual ICollection<DeptContent> DeptContents { get; set; } = new List<DeptContent>();

    public virtual ICollection<DeptJob> DeptJobs { get; set; } = new List<DeptJob>();

    public virtual ICollection<DeptManning> DeptMannings { get; set; } = new List<DeptManning>();

    public virtual ICollection<Dept> Depts { get; set; } = new List<Dept>();

    public virtual ICollection<Disability> Disabilities { get; set; } = new List<Disability>();

    public virtual ICollection<DutyCardBatch> DutyCardBatches { get; set; } = new List<DutyCardBatch>();

    public virtual ICollection<DutyCardRelay> DutyCardRelays { get; set; } = new List<DutyCardRelay>();

    public virtual ICollection<DutyCard> DutyCards { get; set; } = new List<DutyCard>();

    public virtual ICollection<DutyFormat> DutyFormats { get; set; } = new List<DutyFormat>();

    public virtual ICollection<DutyMonthCycle> DutyMonthCycles { get; set; } = new List<DutyMonthCycle>();

    public virtual ICollection<DutyMonth> DutyMonths { get; set; } = new List<DutyMonth>();

    public virtual ICollection<DutyRecord> DutyRecords { get; set; } = new List<DutyRecord>();

    public virtual ICollection<Education> Educations { get; set; } = new List<Education>();

    public virtual ICollection<EmpAward> EmpAwards { get; set; } = new List<EmpAward>();

    public virtual ICollection<EmpDatum> EmpData { get; set; } = new List<EmpDatum>();

    public virtual ICollection<EmpDataWork> EmpDataWorks { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpIdlist> EmpIdlists { get; set; } = new List<EmpIdlist>();

    public virtual ICollection<EmpMonthWork> EmpMonthWorks { get; set; } = new List<EmpMonthWork>();

    public virtual ICollection<EmpPfRecord> EmpPfRecords { get; set; } = new List<EmpPfRecord>();

    public virtual ICollection<EmpReporting> EmpReportings { get; set; } = new List<EmpReporting>();

    public virtual ICollection<EmpRestReward> EmpRestRewards { get; set; } = new List<EmpRestReward>();

    public virtual ICollection<EmpTradeUnion> EmpTradeUnions { get; set; } = new List<EmpTradeUnion>();

    public virtual ICollection<EmpType> EmpTypes { get; set; } = new List<EmpType>();

    public virtual ICollection<EmpWriteOffAbsent> EmpWriteOffAbsents { get; set; } = new List<EmpWriteOffAbsent>();

    public virtual ICollection<ErmOptionGroup> ErmOptionGroups { get; set; } = new List<ErmOptionGroup>();

    public virtual ICollection<GlobalNumber> GlobalNumbers { get; set; } = new List<GlobalNumber>();

    public virtual ICollection<GovGrade> GovGrades { get; set; } = new List<GovGrade>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<GroupInsure> GroupInsures { get; set; } = new List<GroupInsure>();

    public virtual ICollection<HealthAdd> HealthAdds { get; set; } = new List<HealthAdd>();

    public virtual ICollection<HealthCompare> HealthCompares { get; set; } = new List<HealthCompare>();

    public virtual ICollection<HealthInsure> HealthInsures { get; set; } = new List<HealthInsure>();

    public virtual ICollection<HealthRateExp> HealthRateExps { get; set; } = new List<HealthRateExp>();

    public virtual ICollection<HealthRate> HealthRates { get; set; } = new List<HealthRate>();

    public virtual ICollection<Hire> Hires { get; set; } = new List<Hire>();

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjusts { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxCycle> IncomeTaxCycles { get; set; } = new List<IncomeTaxCycle>();

    public virtual ICollection<IncomeTaxDeal> IncomeTaxDeals { get; set; } = new List<IncomeTaxDeal>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPeople { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxRank> IncomeTaxRanks { get; set; } = new List<IncomeTaxRank>();

    public virtual ICollection<IncomeTaxRate> IncomeTaxRates { get; set; } = new List<IncomeTaxRate>();

    public virtual ICollection<IncomeTaxSum> IncomeTaxSums { get; set; } = new List<IncomeTaxSum>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTrans { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<Insurance> Insurances { get; set; } = new List<Insurance>();

    public virtual ICollection<InsureCondition> InsureConditions { get; set; } = new List<InsureCondition>();

    public virtual ICollection<JobFunction> JobFunctions { get; set; } = new List<JobFunction>();

    public virtual ICollection<JobTitle> JobTitles { get; set; } = new List<JobTitle>();

    public virtual ICollection<JobType> JobTypes { get; set; } = new List<JobType>();

    public virtual ICollection<KnowledgeSkill> KnowledgeSkills { get; set; } = new List<KnowledgeSkill>();

    public virtual ICollection<LaborCompare> LaborCompares { get; set; } = new List<LaborCompare>();

    public virtual ICollection<LaborInsure> LaborInsures { get; set; } = new List<LaborInsure>();

    public virtual ICollection<LaborRate> LaborRates { get; set; } = new List<LaborRate>();

    public virtual ICollection<LangCertificate> LangCertificates { get; set; } = new List<LangCertificate>();

    public virtual ICollection<Lang> Langs { get; set; } = new List<Lang>();

    public virtual ICollection<LeaveReward> LeaveRewards { get; set; } = new List<LeaveReward>();

    public virtual ICollection<LicenseType> LicenseTypes { get; set; } = new List<LicenseType>();

    public virtual ICollection<Military> Militaries { get; set; } = new List<Military>();

    public virtual ICollection<Nation> Nations { get; set; } = new List<Nation>();

    public virtual ICollection<NotificationEmail> NotificationEmails { get; set; } = new List<NotificationEmail>();

    public virtual ICollection<Overtime> Overtimes { get; set; } = new List<Overtime>();

    public virtual ICollection<Parameter1> Parameter1s { get; set; } = new List<Parameter1>();

    public virtual ICollection<PayCalculateLog> PayCalculateLogs { get; set; } = new List<PayCalculateLog>();

    public virtual ICollection<PayCycle> PayCycles { get; set; } = new List<PayCycle>();

    public virtual ICollection<PayItem> PayItems { get; set; } = new List<PayItem>();

    public virtual ICollection<PayNoPay> PayNoPays { get; set; } = new List<PayNoPay>();

    public virtual ICollection<PerfectAttCycle> PerfectAttCycles { get; set; } = new List<PerfectAttCycle>();

    public virtual ICollection<PfScale> PfScales { get; set; } = new List<PfScale>();

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<PromotionCycle> PromotionCycles { get; set; } = new List<PromotionCycle>();

    public virtual ICollection<QualificationsDetail> QualificationsDetails { get; set; } = new List<QualificationsDetail>();

    public virtual ICollection<QualificationsType> QualificationsTypes { get; set; } = new List<QualificationsType>();

    public virtual ICollection<RecruitDatum> RecruitData { get; set; } = new List<RecruitDatum>();

    public virtual ICollection<RecruitJob> RecruitJobs { get; set; } = new List<RecruitJob>();

    public virtual ICollection<Relative> Relatives { get; set; } = new List<Relative>();

    public virtual ICollection<RestReward> RestRewards { get; set; } = new List<RestReward>();

    public virtual ICollection<RetireCompare> RetireCompares { get; set; } = new List<RetireCompare>();

    public virtual ICollection<RetireInsure> RetireInsures { get; set; } = new List<RetireInsure>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<SalaryAcct> SalaryAccts { get; set; } = new List<SalaryAcct>();

    public virtual ICollection<SalaryAcctsGroup> SalaryAcctsGroups { get; set; } = new List<SalaryAcctsGroup>();

    public virtual ICollection<SalaryAcctsPtge> SalaryAcctsPtges { get; set; } = new List<SalaryAcctsPtge>();

    public virtual ICollection<SalaryAcctsTran> SalaryAcctsTrans { get; set; } = new List<SalaryAcctsTran>();

    public virtual ICollection<SalaryCheckWork> SalaryCheckWorks { get; set; } = new List<SalaryCheckWork>();

    public virtual ICollection<SalaryItemGroup> SalaryItemGroups { get; set; } = new List<SalaryItemGroup>();

    public virtual ICollection<SalaryItem> SalaryItems { get; set; } = new List<SalaryItem>();

    public virtual ICollection<SalaryPay> SalaryPays { get; set; } = new List<SalaryPay>();

    public virtual ICollection<SalaryType> SalaryTypes { get; set; } = new List<SalaryType>();

    public virtual ICollection<ScheduleChangeLog> ScheduleChangeLogs { get; set; } = new List<ScheduleChangeLog>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual ICollection<SchoolDept> SchoolDepts { get; set; } = new List<SchoolDept>();

    public virtual ICollection<SignParameter> SignParameters { get; set; } = new List<SignParameter>();

    public virtual ICollection<SkillGroup> SkillGroups { get; set; } = new List<SkillGroup>();

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();

    public virtual ICollection<SocialIdentity> SocialIdentities { get; set; } = new List<SocialIdentity>();

    public virtual ICollection<SocialInsure> SocialInsures { get; set; } = new List<SocialInsure>();

    public virtual ICollection<SocialRate> SocialRates { get; set; } = new List<SocialRate>();

    public virtual ICollection<SocialType> SocialTypes { get; set; } = new List<SocialType>();

    public virtual ICollection<SpecialLeave> SpecialLeaves { get; set; } = new List<SpecialLeave>();

    public virtual ICollection<SysEventLog> SysEventLogs { get; set; } = new List<SysEventLog>();

    public virtual ICollection<SysLoginLog> SysLoginLogs { get; set; } = new List<SysLoginLog>();

    public virtual ICollection<TaxArea> TaxAreas { get; set; } = new List<TaxArea>();

    public virtual ICollection<TempEmp> TempEmps { get; set; } = new List<TempEmp>();

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    public virtual ICollection<Tran> Trans { get; set; } = new List<Tran>();

    public virtual ICollection<TransferBank> TransferBanks { get; set; } = new List<TransferBank>();

    public virtual ICollection<TrialEvaluationRecord> TrialEvaluationRecords { get; set; } = new List<TrialEvaluationRecord>();

    public virtual ICollection<TrialEvaluationSet> TrialEvaluationSets { get; set; } = new List<TrialEvaluationSet>();

    public virtual ICollection<WelfareTaxCycle> WelfareTaxCycles { get; set; } = new List<WelfareTaxCycle>();

    public virtual ICollection<WelfareTaxDeal> WelfareTaxDeals { get; set; } = new List<WelfareTaxDeal>();

    public virtual ICollection<WelfareTaxSum> WelfareTaxSums { get; set; } = new List<WelfareTaxSum>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTrans { get; set; } = new List<WelfareTaxTran>();

    public virtual ICollection<WorkCalendar> WorkCalendars { get; set; } = new List<WorkCalendar>();

    public virtual ICollection<WorkLocation> WorkLocations { get; set; } = new List<WorkLocation>();
}
