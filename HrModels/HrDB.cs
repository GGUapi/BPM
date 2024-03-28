using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SyscomBPM.HrModels;

public partial class HrDB : DbContext
{
    public HrDB()
    {
    }

    public HrDB(DbContextOptions<HrDB> options)
        : base(options)
    {
    }

    public virtual DbSet<Aborigine> Aborigines { get; set; }

    public virtual DbSet<Absent> Absents { get; set; }

    public virtual DbSet<AbsentYearGrade> AbsentYearGrades { get; set; }

    public virtual DbSet<AcctCode> AcctCodes { get; set; }

    public virtual DbSet<AcctFormat> AcctFormats { get; set; }

    public virtual DbSet<AcctFormatDetail> AcctFormatDetails { get; set; }

    public virtual DbSet<Award> Awards { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BankFormat> BankFormats { get; set; }

    public virtual DbSet<BankFormatDetail> BankFormatDetails { get; set; }

    public virtual DbSet<BatchSchedule> BatchSchedules { get; set; }

    public virtual DbSet<BonusExclude> BonusExcludes { get; set; }

    public virtual DbSet<BonusExcludeDept> BonusExcludeDepts { get; set; }

    public virtual DbSet<BonusRate> BonusRates { get; set; }

    public virtual DbSet<BonusType> BonusTypes { get; set; }

    public virtual DbSet<BonusTypeDetail> BonusTypeDetails { get; set; }

    public virtual DbSet<BonusWeight> BonusWeights { get; set; }

    public virtual DbSet<Calendar> Calendars { get; set; }

    public virtual DbSet<CareerType> CareerTypes { get; set; }

    public virtual DbSet<CasualCycle> CasualCycles { get; set; }

    public virtual DbSet<CasualForm> CasualForms { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ClassCategory> ClassCategories { get; set; }

    public virtual DbSet<ClassGroup> ClassGroups { get; set; }

    public virtual DbSet<ClassTime> ClassTimes { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CompanyDatum> CompanyData { get; set; }

    public virtual DbSet<CompanyEmpAmount> CompanyEmpAmounts { get; set; }

    public virtual DbSet<CompanyHealthAdd> CompanyHealthAdds { get; set; }

    public virtual DbSet<CompanyInsure> CompanyInsures { get; set; }

    public virtual DbSet<CompanyUser> CompanyUsers { get; set; }

    public virtual DbSet<Competency> Competencies { get; set; }

    public virtual DbSet<CompetencyGroup> CompetencyGroups { get; set; }

    public virtual DbSet<CompetencyLevel> CompetencyLevels { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Cost> Costs { get; set; }

    public virtual DbSet<CostCenter> CostCenters { get; set; }

    public virtual DbSet<CostCenterStd> CostCenterStds { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<DeliveryDatum> DeliveryData { get; set; }

    public virtual DbSet<DeliveryDetail> DeliveryDetails { get; set; }

    public virtual DbSet<DeliveryObject> DeliveryObjects { get; set; }

    public virtual DbSet<DeliveryRecord> DeliveryRecords { get; set; }

    public virtual DbSet<DeliveryUpload> DeliveryUploads { get; set; }

    public virtual DbSet<DeliveryWindow> DeliveryWindows { get; set; }

    public virtual DbSet<Dept> Depts { get; set; }

    public virtual DbSet<DeptChange> DeptChanges { get; set; }

    public virtual DbSet<DeptContent> DeptContents { get; set; }

    public virtual DbSet<DeptJob> DeptJobs { get; set; }

    public virtual DbSet<DeptJobCompetency> DeptJobCompetencies { get; set; }

    public virtual DbSet<DeptJobDutyOfEmployee> DeptJobDutyOfEmployees { get; set; }

    public virtual DbSet<DeptJobKnowledgeSkill> DeptJobKnowledgeSkills { get; set; }

    public virtual DbSet<DeptJobRequire> DeptJobRequires { get; set; }

    public virtual DbSet<DeptManning> DeptMannings { get; set; }

    public virtual DbSet<DeptManningDetail> DeptManningDetails { get; set; }

    public virtual DbSet<Disability> Disabilities { get; set; }

    public virtual DbSet<DutyCard> DutyCards { get; set; }

    public virtual DbSet<DutyCardBatch> DutyCardBatches { get; set; }

    public virtual DbSet<DutyCardRelay> DutyCardRelays { get; set; }

    public virtual DbSet<DutyFormat> DutyFormats { get; set; }

    public virtual DbSet<DutyMonth> DutyMonths { get; set; }

    public virtual DbSet<DutyMonthCycle> DutyMonthCycles { get; set; }

    public virtual DbSet<DutyMonthResult> DutyMonthResults { get; set; }

    public virtual DbSet<DutyRecord> DutyRecords { get; set; }

    public virtual DbSet<DutyResult> DutyResults { get; set; }

    public virtual DbSet<Education> Educations { get; set; }

    public virtual DbSet<Email> Emails { get; set; }

    public virtual DbSet<EmailUpload> EmailUploads { get; set; }

    public virtual DbSet<EmpAbsent> EmpAbsents { get; set; }

    public virtual DbSet<EmpAbsentRelay> EmpAbsentRelays { get; set; }

    public virtual DbSet<EmpAbsentSignStep> EmpAbsentSignSteps { get; set; }

    public virtual DbSet<EmpAllowance> EmpAllowances { get; set; }

    public virtual DbSet<EmpAward> EmpAwards { get; set; }

    public virtual DbSet<EmpBank> EmpBanks { get; set; }

    public virtual DbSet<EmpBonu> EmpBonus { get; set; }

    public virtual DbSet<EmpCareer> EmpCareers { get; set; }

    public virtual DbSet<EmpChange> EmpChanges { get; set; }

    public virtual DbSet<EmpChangeDetail> EmpChangeDetails { get; set; }

    public virtual DbSet<EmpChangeItem> EmpChangeItems { get; set; }

    public virtual DbSet<EmpClassChange> EmpClassChanges { get; set; }

    public virtual DbSet<EmpContract> EmpContracts { get; set; }

    public virtual DbSet<EmpCostCenter> EmpCostCenters { get; set; }

    public virtual DbSet<EmpDataPersonal> EmpDataPersonals { get; set; }

    public virtual DbSet<EmpDataPhoto> EmpDataPhotos { get; set; }

    public virtual DbSet<EmpDataPhotoTemp> EmpDataPhotoTemps { get; set; }

    public virtual DbSet<EmpDataWork> EmpDataWorks { get; set; }

    public virtual DbSet<EmpDatum> EmpData { get; set; }

    public virtual DbSet<EmpDoor> EmpDoors { get; set; }

    public virtual DbSet<EmpDutyCard> EmpDutyCards { get; set; }

    public virtual DbSet<EmpEducation> EmpEducations { get; set; }

    public virtual DbSet<EmpEnforce> EmpEnforces { get; set; }

    public virtual DbSet<EmpEnforceDatum> EmpEnforceData { get; set; }

    public virtual DbSet<EmpEnforceDetail> EmpEnforceDetails { get; set; }

    public virtual DbSet<EmpEnforcelimit> EmpEnforcelimits { get; set; }

    public virtual DbSet<EmpGeneralHoliday> EmpGeneralHolidays { get; set; }

    public virtual DbSet<EmpGroup> EmpGroups { get; set; }

    public virtual DbSet<EmpGuarantee> EmpGuarantees { get; set; }

    public virtual DbSet<EmpHealth> EmpHealths { get; set; }

    public virtual DbSet<EmpHealthAdd> EmpHealthAdds { get; set; }

    public virtual DbSet<EmpHealthMember> EmpHealthMembers { get; set; }

    public virtual DbSet<EmpHealthParttime> EmpHealthParttimes { get; set; }

    public virtual DbSet<EmpHealthYear> EmpHealthYears { get; set; }

    public virtual DbSet<EmpHoliday> EmpHolidays { get; set; }

    public virtual DbSet<EmpIdlist> EmpIdlists { get; set; }

    public virtual DbSet<EmpInsureCostAdjust> EmpInsureCostAdjusts { get; set; }

    public virtual DbSet<EmpJobAssume> EmpJobAssumes { get; set; }

    public virtual DbSet<EmpJobExp> EmpJobExps { get; set; }

    public virtual DbSet<EmpLabor> EmpLabors { get; set; }

    public virtual DbSet<EmpLang> EmpLangs { get; set; }

    public virtual DbSet<EmpLangCertificate> EmpLangCertificates { get; set; }

    public virtual DbSet<EmpLayoff> EmpLayoffs { get; set; }

    public virtual DbSet<EmpLicense> EmpLicenses { get; set; }

    public virtual DbSet<EmpMember> EmpMembers { get; set; }

    public virtual DbSet<EmpMilitary> EmpMilitaries { get; set; }

    public virtual DbSet<EmpMonthWork> EmpMonthWorks { get; set; }

    public virtual DbSet<EmpOvertime> EmpOvertimes { get; set; }

    public virtual DbSet<EmpOvertimeRelay> EmpOvertimeRelays { get; set; }

    public virtual DbSet<EmpPfPeriod> EmpPfPeriods { get; set; }

    public virtual DbSet<EmpPfRecord> EmpPfRecords { get; set; }

    public virtual DbSet<EmpPfScale> EmpPfScales { get; set; }

    public virtual DbSet<EmpProject> EmpProjects { get; set; }

    public virtual DbSet<EmpProjectCost> EmpProjectCosts { get; set; }

    public virtual DbSet<EmpProjectCostDetail> EmpProjectCostDetails { get; set; }

    public virtual DbSet<EmpReporting> EmpReportings { get; set; }

    public virtual DbSet<EmpRestReward> EmpRestRewards { get; set; }

    public virtual DbSet<EmpRestRewardDetail> EmpRestRewardDetails { get; set; }

    public virtual DbSet<EmpRetire> EmpRetires { get; set; }

    public virtual DbSet<EmpRetirement> EmpRetirements { get; set; }

    public virtual DbSet<EmpSalary> EmpSalaries { get; set; }

    public virtual DbSet<EmpSchedule> EmpSchedules { get; set; }

    public virtual DbSet<EmpScheduleDetail> EmpScheduleDetails { get; set; }

    public virtual DbSet<EmpScheduleTime> EmpScheduleTimes { get; set; }

    public virtual DbSet<EmpSend> EmpSends { get; set; }

    public virtual DbSet<EmpSignDept> EmpSignDepts { get; set; }

    public virtual DbSet<EmpSocial> EmpSocials { get; set; }

    public virtual DbSet<EmpSocialDetail> EmpSocialDetails { get; set; }

    public virtual DbSet<EmpStayBack> EmpStayBacks { get; set; }

    public virtual DbSet<EmpTradeUnion> EmpTradeUnions { get; set; }

    public virtual DbSet<EmpTraining> EmpTrainings { get; set; }

    public virtual DbSet<EmpTransfer> EmpTransfers { get; set; }

    public virtual DbSet<EmpType> EmpTypes { get; set; }

    public virtual DbSet<EmpWorkAdjust> EmpWorkAdjusts { get; set; }

    public virtual DbSet<EmpWriteOffAbsent> EmpWriteOffAbsents { get; set; }

    public virtual DbSet<EmpWriteOffAbsentDetail> EmpWriteOffAbsentDetails { get; set; }

    public virtual DbSet<ErmOption> ErmOptions { get; set; }

    public virtual DbSet<ErmOptionGroup> ErmOptionGroups { get; set; }

    public virtual DbSet<ExcelSetting> ExcelSettings { get; set; }

    public virtual DbSet<ExchangeRate> ExchangeRates { get; set; }

    public virtual DbSet<ExpenseItem> ExpenseItems { get; set; }

    public virtual DbSet<FollowDatum> FollowData { get; set; }

    public virtual DbSet<Function> Functions { get; set; }

    public virtual DbSet<GlobalNumber> GlobalNumbers { get; set; }

    public virtual DbSet<GlobalNumberCurrent> GlobalNumberCurrents { get; set; }

    public virtual DbSet<GlobalNumberRule> GlobalNumberRules { get; set; }

    public virtual DbSet<GovGrade> GovGrades { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<GroupInsure> GroupInsures { get; set; }

    public virtual DbSet<HeadCount> HeadCounts { get; set; }

    public virtual DbSet<HealthAdd> HealthAdds { get; set; }

    public virtual DbSet<HealthCompare> HealthCompares { get; set; }

    public virtual DbSet<HealthInsure> HealthInsures { get; set; }

    public virtual DbSet<HealthRate> HealthRates { get; set; }

    public virtual DbSet<HealthRateExp> HealthRateExps { get; set; }

    public virtual DbSet<HealthRateWork> HealthRateWorks { get; set; }

    public virtual DbSet<Hire> Hires { get; set; }

    public virtual DbSet<IncomeTaxAdjust> IncomeTaxAdjusts { get; set; }

    public virtual DbSet<IncomeTaxCycle> IncomeTaxCycles { get; set; }

    public virtual DbSet<IncomeTaxDeal> IncomeTaxDeals { get; set; }

    public virtual DbSet<IncomeTaxPerson> IncomeTaxPeople { get; set; }

    public virtual DbSet<IncomeTaxRank> IncomeTaxRanks { get; set; }

    public virtual DbSet<IncomeTaxRate> IncomeTaxRates { get; set; }

    public virtual DbSet<IncomeTaxSum> IncomeTaxSums { get; set; }

    public virtual DbSet<IncomeTaxTran> IncomeTaxTrans { get; set; }

    public virtual DbSet<IncomeTaxType> IncomeTaxTypes { get; set; }

    public virtual DbSet<Insurance> Insurances { get; set; }

    public virtual DbSet<InsureCompare> InsureCompares { get; set; }

    public virtual DbSet<InsureCondition> InsureConditions { get; set; }

    public virtual DbSet<InterviewDatum> InterviewData { get; set; }

    public virtual DbSet<InterviewRecord> InterviewRecords { get; set; }

    public virtual DbSet<JobFunction> JobFunctions { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<JobType> JobTypes { get; set; }

    public virtual DbSet<KnowledgeSkill> KnowledgeSkills { get; set; }

    public virtual DbSet<LaborCompare> LaborCompares { get; set; }

    public virtual DbSet<LaborInsure> LaborInsures { get; set; }

    public virtual DbSet<LaborInsureDay> LaborInsureDays { get; set; }

    public virtual DbSet<LaborRate> LaborRates { get; set; }

    public virtual DbSet<LaborRateWork> LaborRateWorks { get; set; }

    public virtual DbSet<Lang> Langs { get; set; }

    public virtual DbSet<LangCertificate> LangCertificates { get; set; }

    public virtual DbSet<LangCertificateGroup> LangCertificateGroups { get; set; }

    public virtual DbSet<LeaveReward> LeaveRewards { get; set; }

    public virtual DbSet<LeaveRewardDetail> LeaveRewardDetails { get; set; }

    public virtual DbSet<LicenseType> LicenseTypes { get; set; }

    public virtual DbSet<LogTrigger> LogTriggers { get; set; }

    public virtual DbSet<Military> Militaries { get; set; }

    public virtual DbSet<Nation> Nations { get; set; }

    public virtual DbSet<NotificationEmail> NotificationEmails { get; set; }

    public virtual DbSet<NotificationEmailRecipient> NotificationEmailRecipients { get; set; }

    public virtual DbSet<Overtime> Overtimes { get; set; }

    public virtual DbSet<Parameter> Parameters { get; set; }

    public virtual DbSet<Parameter1> Parameters1 { get; set; }

    public virtual DbSet<ParametersDetail> ParametersDetails { get; set; }

    public virtual DbSet<ParametersFlex> ParametersFlexes { get; set; }

    public virtual DbSet<PayCalculateLog> PayCalculateLogs { get; set; }

    public virtual DbSet<PayCycle> PayCycles { get; set; }

    public virtual DbSet<PayItem> PayItems { get; set; }

    public virtual DbSet<PayNoPay> PayNoPays { get; set; }

    public virtual DbSet<PerfectAttCycle> PerfectAttCycles { get; set; }

    public virtual DbSet<PerfectAttDetail> PerfectAttDetails { get; set; }

    public virtual DbSet<PfScale> PfScales { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectExperience> ProjectExperiences { get; set; }

    public virtual DbSet<PromotionCycle> PromotionCycles { get; set; }

    public virtual DbSet<PromotionCyclePfScale> PromotionCyclePfScales { get; set; }

    public virtual DbSet<PromotionEmp> PromotionEmps { get; set; }

    public virtual DbSet<PromotionLicenseType> PromotionLicenseTypes { get; set; }

    public virtual DbSet<QualificationsDetail> QualificationsDetails { get; set; }

    public virtual DbSet<QualificationsType> QualificationsTypes { get; set; }

    public virtual DbSet<RecruitCareer> RecruitCareers { get; set; }

    public virtual DbSet<RecruitDatum> RecruitData { get; set; }

    public virtual DbSet<RecruitJob> RecruitJobs { get; set; }

    public virtual DbSet<RecruitLang> RecruitLangs { get; set; }

    public virtual DbSet<RecruitProject> RecruitProjects { get; set; }

    public virtual DbSet<RecruitSkill> RecruitSkills { get; set; }

    public virtual DbSet<RecruitUpload> RecruitUploads { get; set; }

    public virtual DbSet<Relative> Relatives { get; set; }

    public virtual DbSet<ReportTemplate> ReportTemplates { get; set; }

    public virtual DbSet<RestReward> RestRewards { get; set; }

    public virtual DbSet<RestRewardDetail> RestRewardDetails { get; set; }

    public virtual DbSet<RetireCompare> RetireCompares { get; set; }

    public virtual DbSet<RetireInsure> RetireInsures { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleFunction> RoleFunctions { get; set; }

    public virtual DbSet<SalaryAcct> SalaryAccts { get; set; }

    public virtual DbSet<SalaryAcctsGroup> SalaryAcctsGroups { get; set; }

    public virtual DbSet<SalaryAcctsGroupDetail> SalaryAcctsGroupDetails { get; set; }

    public virtual DbSet<SalaryAcctsPtge> SalaryAcctsPtges { get; set; }

    public virtual DbSet<SalaryAcctsTran> SalaryAcctsTrans { get; set; }

    public virtual DbSet<SalaryAllowance> SalaryAllowances { get; set; }

    public virtual DbSet<SalaryCheck> SalaryChecks { get; set; }

    public virtual DbSet<SalaryCheckWork> SalaryCheckWorks { get; set; }

    public virtual DbSet<SalaryDatum> SalaryData { get; set; }

    public virtual DbSet<SalaryItem> SalaryItems { get; set; }

    public virtual DbSet<SalaryItemGroup> SalaryItemGroups { get; set; }

    public virtual DbSet<SalaryPay> SalaryPays { get; set; }

    public virtual DbSet<SalaryReverse> SalaryReverses { get; set; }

    public virtual DbSet<SalaryRole> SalaryRoles { get; set; }

    public virtual DbSet<SalaryRoleDetail> SalaryRoleDetails { get; set; }

    public virtual DbSet<SalaryType> SalaryTypes { get; set; }

    public virtual DbSet<SalaryTypeDetail> SalaryTypeDetails { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<ScheduleChangeLog> ScheduleChangeLogs { get; set; }

    public virtual DbSet<ScheduleSub> ScheduleSubs { get; set; }

    public virtual DbSet<ScheduleSubDetail> ScheduleSubDetails { get; set; }

    public virtual DbSet<ScheduleUploadLog> ScheduleUploadLogs { get; set; }

    public virtual DbSet<SchoolDept> SchoolDepts { get; set; }

    public virtual DbSet<Sendsm> Sendsms { get; set; }

    public virtual DbSet<SignParameter> SignParameters { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<SkillGroup> SkillGroups { get; set; }

    public virtual DbSet<SocialIdentity> SocialIdentities { get; set; }

    public virtual DbSet<SocialInsure> SocialInsures { get; set; }

    public virtual DbSet<SocialRate> SocialRates { get; set; }

    public virtual DbSet<SocialType> SocialTypes { get; set; }

    public virtual DbSet<SpecialLeave> SpecialLeaves { get; set; }

    public virtual DbSet<SysDataLog> SysDataLogs { get; set; }

    public virtual DbSet<SysEventLog> SysEventLogs { get; set; }

    public virtual DbSet<SysLoginLog> SysLoginLogs { get; set; }

    public virtual DbSet<SysParameter> SysParameters { get; set; }

    public virtual DbSet<TaxArea> TaxAreas { get; set; }

    public virtual DbSet<TempAttachment> TempAttachments { get; set; }

    public virtual DbSet<TempEmp> TempEmps { get; set; }

    public virtual DbSet<Timetable> Timetables { get; set; }

    public virtual DbSet<TimetableSet> TimetableSets { get; set; }

    public virtual DbSet<Tran> Trans { get; set; }

    public virtual DbSet<TransferBank> TransferBanks { get; set; }

    public virtual DbSet<TrialEvaluationRecord> TrialEvaluationRecords { get; set; }

    public virtual DbSet<TrialEvaluationSet> TrialEvaluationSets { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwDept> VwDepts { get; set; }

    public virtual DbSet<VwEmpDatum> VwEmpData { get; set; }

    public virtual DbSet<WelfareTaxCycle> WelfareTaxCycles { get; set; }

    public virtual DbSet<WelfareTaxDeal> WelfareTaxDeals { get; set; }

    public virtual DbSet<WelfareTaxSum> WelfareTaxSums { get; set; }

    public virtual DbSet<WelfareTaxTran> WelfareTaxTrans { get; set; }

    public virtual DbSet<WorkCalendar> WorkCalendars { get; set; }

    public virtual DbSet<WorkCalendarHoliday> WorkCalendarHolidays { get; set; }

    public virtual DbSet<WorkLocation> WorkLocations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Initial Catalog=HRIS_TIA;Persist Security Info=False;User ID=sa;Password=P@ssw0rd;Encrypt=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aborigine>(entity =>
        {
            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Aborigines").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("原住民族別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("原住民族別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Aborigines)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Aborigines_Company");
        });

        modelBuilder.Entity<Absent>(entity =>
        {
            entity.ToTable("Absent");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentNameEn).HasMaxLength(30);
            entity.Property(e => e.ApplyDays).HasComment("申請天數");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CalculatedNumber).HasComment("計算單位數");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("假別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasComment("適用性別(A:所有/M:男性/F:女性)");
            entity.Property(e => e.Holidays).HasComment("包含例假日");
            entity.Property(e => e.MinNumber).HasComment("最小計算數");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("假別名稱");
            entity.Property(e => e.NewDefault).HasComment("新進預設true");
            entity.Property(e => e.NonLeave).HasComment("核發全勤");
            entity.Property(e => e.ParentAbsentId)
                .HasComment("母假別")
                .HasColumnName("ParentAbsent_ID");
            entity.Property(e => e.RelieveDays).HasComment("免計天數");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.SalaryRate).HasComment("給薪比率");
            entity.Property(e => e.SignatureLevel1).HasComment("簽核層級1(配合EIP加簽功能使用，)");
            entity.Property(e => e.SignatureLevel2).HasComment("簽核層級2(配合EIP加簽功能使用)");
            entity.Property(e => e.SignatureLevel3).HasComment("簽核層級3(配合EIP加簽功能使用)");
            entity.Property(e => e.StandardNumber).HasComment("標準可用數");
            entity.Property(e => e.Unit)
                .HasMaxLength(1)
                .HasComment("單位");
            entity.Property(e => e.YearCalWay)
                .HasMaxLength(10)
                .HasComment("年資計算方式");
            entity.Property(e => e.YearCalWayFlag).HasComment("若為true則顯示依年資計算");
            entity.Property(e => e.YearCarryWay)
                .HasMaxLength(1)
                .HasComment("給假數進位方式");
            entity.Property(e => e.YearCntWay)
                .HasMaxLength(1)
                .HasComment("停用");
            entity.Property(e => e.YearRoundWay)
                .HasMaxLength(1)
                .HasComment("給假數進位單位:日/時/假扣單位");

            entity.HasOne(d => d.Company).WithMany(p => p.Absents)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Absent_Company");

            entity.HasOne(d => d.ParentAbsent).WithMany(p => p.InverseParentAbsent)
                .HasForeignKey(d => d.ParentAbsentId)
                .HasConstraintName("FK_ParentAbsent_Absent");
        });

        modelBuilder.Entity<AbsentYearGrade>(entity =>
        {
            entity.ToTable("AbsentYearGrade");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.CareerYear).HasComment("年資屆滿");
            entity.Property(e => e.HolidayNumber).HasComment("可休假數");

            entity.HasOne(d => d.Absent).WithMany(p => p.AbsentYearGrades)
                .HasForeignKey(d => d.AbsentId)
                .HasConstraintName("FK_AbsentYearGrade_Absent");
        });

        modelBuilder.Entity<AcctCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AccountCode");

            entity.ToTable("AcctCode");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(12)
                .HasComment("分錄代碼");
            entity.Property(e => e.CompanyAcct)
                .HasMaxLength(20)
                .HasComment("公司銀行帳號");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("分錄名稱");
            entity.Property(e => e.TransferFileName)
                .HasMaxLength(30)
                .HasComment("轉檔名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.AcctCodes)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_AcctCode_Company");
        });

        modelBuilder.Entity<AcctFormat>(entity =>
        {
            entity.ToTable("AcctFormat");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AcctCodeId)
                .HasComment("分錄檔代碼")
                .HasColumnName("AcctCode_ID");
            entity.Property(e => e.AcctFormatType)
                .HasMaxLength(1)
                .HasComment("1:首筆/2:資料明細/3:尾筆");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("格式名稱");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.AcctCode).WithMany(p => p.AcctFormats)
                .HasForeignKey(d => d.AcctCodeId)
                .HasConstraintName("FK_AcctFormat_AcctCode");
        });

        modelBuilder.Entity<AcctFormatDetail>(entity =>
        {
            entity.ToTable("AcctFormatDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AcctFormatId)
                .HasComment("分錄檔案轉出格式主檔代碼")
                .HasColumnName("AcctFormat_ID");
            entity.Property(e => e.AlignLeft).HasComment("靠左對齊(true:靠左/false:靠右)");
            entity.Property(e => e.BeginLoc).HasComment("位置(起)");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.EndLoc).HasComment("位置(迄)");
            entity.Property(e => e.FixValue)
                .HasMaxLength(40)
                .HasComment("固定值");
            entity.Property(e => e.FullValue)
                .HasMaxLength(1)
                .HasComment("1:不足資料補0/2:不足資料補空白");
            entity.Property(e => e.SysParametersId)
                .HasComment("分錄檔案轉出格式資料項目")
                .HasColumnName("SysParameters_ID");

            entity.HasOne(d => d.AcctFormat).WithMany(p => p.AcctFormatDetails)
                .HasForeignKey(d => d.AcctFormatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AcctFormatDetail_AcctFormat");

            entity.HasOne(d => d.SysParameters).WithMany(p => p.AcctFormatDetails)
                .HasForeignKey(d => d.SysParametersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AcctFormatDetail_SysParameters");
        });

        modelBuilder.Entity<Award>(entity =>
        {
            entity.ToTable("Award");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Award").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'代碼')")
                .HasComment("獎懲代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'獎懲名稱')")
                .HasComment("獎懲名稱");
            entity.Property(e => e.PmScore)
                .HasComment("計分(-99.99~99.99)")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Awards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Award_Company");
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.ToTable("Bank");

            entity.Property(e => e.Id)
                .HasComment("幣別代碼")
                .HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(55)
                .HasComment("銀行代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CurrencyId)
                .HasComment("幣別代碼")
                .HasColumnName("Currency_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("銀行名稱");
            entity.Property(e => e.TransferFileName)
                .HasMaxLength(30)
                .HasComment("轉檔名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Banks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bank_Company");

            entity.HasOne(d => d.Currency).WithMany(p => p.Banks)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bank_Currency");
        });

        modelBuilder.Entity<BankFormat>(entity =>
        {
            entity.ToTable("BankFormat");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BankFormatType)
                .HasMaxLength(1)
                .HasComment("銀行轉帳格式資料項目(1:首筆/2:資料明細/3:尾筆)");
            entity.Property(e => e.BankId)
                .HasComment("銀行代碼")
                .HasColumnName("Bank_ID");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("格式名稱");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.Bank).WithMany(p => p.BankFormats)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankFormat_Bank");
        });

        modelBuilder.Entity<BankFormatDetail>(entity =>
        {
            entity.ToTable("BankFormatDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AlignLeft).HasComment("靠左對齊(true:靠左/false:靠右)");
            entity.Property(e => e.BankFormatId)
                .HasComment("銀行轉帳格式主檔代碼")
                .HasColumnName("BankFormat_ID");
            entity.Property(e => e.BeginLoc).HasComment("位置(起)");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.EndLoc).HasComment("位置(迄)");
            entity.Property(e => e.FixValue)
                .HasMaxLength(40)
                .HasComment("固定值");
            entity.Property(e => e.FullValue)
                .HasMaxLength(1)
                .HasComment("1:不足資料補0/2:不足資料補空白");
            entity.Property(e => e.SysParametersId)
                .HasComment("銀行轉帳格式資料項目")
                .HasColumnName("SysParameters_ID");

            entity.HasOne(d => d.BankFormat).WithMany(p => p.BankFormatDetails)
                .HasForeignKey(d => d.BankFormatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankFormatDetail_BankFormat");

            entity.HasOne(d => d.SysParameters).WithMany(p => p.BankFormatDetails)
                .HasForeignKey(d => d.SysParametersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankFormatDetail_BankFormatDetail1");
        });

        modelBuilder.Entity<BatchSchedule>(entity =>
        {
            entity.ToTable("BatchSchedule");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.CalculateType)
                .HasMaxLength(15)
                .HasComment("計薪類別");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.ExcuteDate).HasColumnType("datetime");
            entity.Property(e => e.ExecFlag).HasComment("是否執行中");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("計薪單號");

            entity.HasOne(d => d.Company).WithMany(p => p.BatchSchedules)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BatchSchedule_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.BatchSchedules)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BatchSchedule_User");
        });

        modelBuilder.Entity<BonusExclude>(entity =>
        {
            entity.ToTable("BonusExclude");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmpData).WithMany(p => p.BonusExcludes)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusExclude_EmpData");
        });

        modelBuilder.Entity<BonusExcludeDept>(entity =>
        {
            entity.ToTable("BonusExcludeDept");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.BonusExcludeDepts)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusExcludeDept_User");

            entity.HasOne(d => d.Dept).WithMany(p => p.BonusExcludeDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusExcludeDept_Dept");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.BonusExcludeDepts)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusExcludeDept_JobTitle");
        });

        modelBuilder.Entity<BonusRate>(entity =>
        {
            entity.ToTable("BonusRate");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BonusYearMonth)
                .HasMaxLength(7)
                .HasComment("獎金年月");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.RateValue).HasComment("績效參數值");

            entity.HasOne(d => d.Dept).WithMany(p => p.BonusRates)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusRate_Dept");
        });

        modelBuilder.Entity<BonusType>(entity =>
        {
            entity.ToTable("BonusType");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.FixedIndex).HasComment("固定指標");
            entity.Property(e => e.HireId)
                .HasComment("雇用別")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Overweight).HasComment("加碼數");

            entity.HasOne(d => d.Company).WithMany(p => p.BonusTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusType_Company");

            entity.HasOne(d => d.Hire).WithMany(p => p.BonusTypes)
                .HasForeignKey(d => d.HireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusType_Hire");
        });

        modelBuilder.Entity<BonusTypeDetail>(entity =>
        {
            entity.ToTable("BonusTypeDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BonusTypeId)
                .HasComment("績效類別代碼")
                .HasColumnName("BonusType_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");

            entity.HasOne(d => d.BonusType).WithMany(p => p.BonusTypeDetails)
                .HasForeignKey(d => d.BonusTypeId)
                .HasConstraintName("FK_BonusTypeDetail_BonusType");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.BonusTypeDetails)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusTypeDetail_User");

            entity.HasOne(d => d.Dept).WithMany(p => p.BonusTypeDetails)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusTypeDetail_Dept");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.BonusTypeDetails)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusTypeDetail_JobTitle");
        });

        modelBuilder.Entity<BonusWeight>(entity =>
        {
            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.BonusYearMonth)
                .HasMaxLength(7)
                .HasComment("獎金年月");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.WeightsValue).HasComment("權數");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.BonusWeights)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusWeights_JobTitle");
        });

        modelBuilder.Entity<Calendar>(entity =>
        {
            entity.ToTable("Calendar");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CalendarDay)
                .HasComment("日曆日期")
                .HasColumnType("datetime");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");

            entity.HasOne(d => d.Timetable).WithMany(p => p.Calendars)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Calendar_Timetable");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.Calendars)
                .HasForeignKey(d => d.WorkCalendarId)
                .HasConstraintName("FK_Calendar_WorkCalendar");
        });

        modelBuilder.Entity<CareerType>(entity =>
        {
            entity.ToTable("CareerType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(12)
                .HasComment("業務類別代碼");
            entity.Property(e => e.Name).HasComment("業務類別名稱");
        });

        modelBuilder.Entity<CasualCycle>(entity =>
        {
            entity.ToTable("CasualCycle");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CasualFormNo)
                .HasMaxLength(15)
                .HasComment("臨時工計薪批號");
            entity.Property(e => e.CasualPayDate)
                .HasComment("轉例外薪資生效日")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CountBeginDate)
                .HasComment("計薪日期起")
                .HasColumnType("datetime");
            entity.Property(e => e.CountEndDate)
                .HasComment("計薪日期迄")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.LockFlag)
                .HasMaxLength(1)
                .HasComment("資料鎖定標記");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.CasualCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CasualCycle_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.CasualCycleCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CasualCycle_User");

            entity.HasOne(d => d.SalaryItemNavigation).WithMany(p => p.CasualCycles)
                .HasForeignKey(d => d.SalaryItem)
                .HasConstraintName("FK_CasualCycle_SalaryItem");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.CasualCycleUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_CasualCycle_User1");
        });

        modelBuilder.Entity<CasualForm>(entity =>
        {
            entity.ToTable("CasualForm");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Allowance).HasComment("車馬費");
            entity.Property(e => e.CardKeep).HasComment("卡號延用");
            entity.Property(e => e.CardNo)
                .HasMaxLength(20)
                .HasComment("卡號");
            entity.Property(e => e.CashFlag).HasComment("現金發放標記");
            entity.Property(e => e.CasualFormNo)
                .HasMaxLength(15)
                .HasComment("臨時工計薪批號");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.CompanyLabor).HasComment("勞保公司負擔");
            entity.Property(e => e.CompanyRetirement).HasComment("勞退公司負擔");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.DaySalary).HasComment("本日薪資總合");
            entity.Property(e => e.DefaultEndTime)
                .HasMaxLength(5)
                .HasComment("預定下班時間");
            entity.Property(e => e.DefaultStartTime)
                .HasMaxLength(5)
                .HasComment("預定上班時間");
            entity.Property(e => e.DefaultWorkHours).HasComment("預定上班時數");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.DiningHours).HasComment("用餐時數");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTime)
                .HasMaxLength(5)
                .HasComment("結束時間");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.PersonalLabor).HasComment("勞保個人負擔");
            entity.Property(e => e.PortalCasualFormId).HasColumnName("Portal_CasualFormID");
            entity.Property(e => e.Salary).HasComment("薪資");
            entity.Property(e => e.SalaryUnit)
                .HasMaxLength(1)
                .HasComment("計薪單位");
            entity.Property(e => e.StartTime)
                .HasMaxLength(5)
                .HasComment("開始時間");
            entity.Property(e => e.Status)
                .HasMaxLength(7)
                .HasComment("投保身分");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.Class).WithMany(p => p.CasualForms)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_CasualForm_Class");

            entity.HasOne(d => d.Cost).WithMany(p => p.CasualForms)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CasualForm_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.CasualForms)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CasualForm_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.CasualForms)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CasualForm_EmpData");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.ToTable("Class");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassCategoryId).HasColumnName("ClassCategory_ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("班別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.DiningBegin1)
                .HasMaxLength(5)
                .HasComment("用餐時間1(起)");
            entity.Property(e => e.DiningBegin2)
                .HasMaxLength(5)
                .HasComment("用餐時間2(起)");
            entity.Property(e => e.DiningBegin3)
                .HasMaxLength(5)
                .HasComment("用餐時間3(起)");
            entity.Property(e => e.DiningBegin4)
                .HasMaxLength(5)
                .HasComment("用餐時間4(起)");
            entity.Property(e => e.DiningEnd1)
                .HasMaxLength(5)
                .HasComment("用餐時間1(迄)");
            entity.Property(e => e.DiningEnd2)
                .HasMaxLength(5)
                .HasComment("用餐時間2(迄)");
            entity.Property(e => e.DiningEnd3)
                .HasMaxLength(5)
                .HasComment("用餐時間3(迄)");
            entity.Property(e => e.DiningEnd4)
                .HasMaxLength(5)
                .HasComment("用餐時間4(迄)");
            entity.Property(e => e.EarlyLeaveTime).HasComment("早退時間");
            entity.Property(e => e.FlexibleTime).HasComment("彈性上班時間");
            entity.Property(e => e.ForeignMinHours).HasComment("外勞津貼最小時數");
            entity.Property(e => e.ForeignMoney).HasComment("外勞津貼");
            entity.Property(e => e.IsEnabled)
                .IsRequired()
                .HasDefaultValueSql("((1))")
                .HasComment("是否啟用");
            entity.Property(e => e.LateTime).HasComment("遲到時間");
            entity.Property(e => e.LocalMinHours).HasComment("本勞津貼最小時數");
            entity.Property(e => e.LocalMoney).HasComment("本勞津貼");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("班別名稱");
            entity.Property(e => e.WorkBuffer).HasComment("上班緩衝時間");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.ClassCategory).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassCategoryId)
                .HasConstraintName("FK_Class_ClassCategory");

            entity.HasOne(d => d.Company).WithMany(p => p.Classes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Company");
        });

        modelBuilder.Entity<ClassCategory>(entity =>
        {
            entity.ToTable("ClassCategory");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("彙總類別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("彙總類別職稱");

            entity.HasOne(d => d.Company).WithMany(p => p.ClassCategories)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassCategory_Company");
        });

        modelBuilder.Entity<ClassGroup>(entity =>
        {
            entity.ToTable("ClassGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassGroupCycle)
                .HasMaxLength(200)
                .HasComment("循環方式");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.HolidayCycle).HasComment("假日循環");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasComment("班別群組名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.ClassGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassGroup_Company");
        });

        modelBuilder.Entity<ClassTime>(entity =>
        {
            entity.ToTable("ClassTime");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.ClassTimeOrder).HasComment("順序");
            entity.Property(e => e.EndTime)
                .HasMaxLength(5)
                .HasComment("結束時間");
            entity.Property(e => e.StartTime)
                .HasMaxLength(5)
                .HasComment("開始時間");

            entity.HasOne(d => d.Class).WithMany(p => p.ClassTimes)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassTime_Class");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_COMPANY");

            entity.ToTable("Company");

            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CountNumber).HasComment("計薪中人數");
            entity.Property(e => e.CountStatement)
                .HasComment("薪資月結日期")
                .HasColumnType("datetime");
            entity.Property(e => e.DutyStatement)
                .HasComment("考勤月結日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.MainFlag).HasComment("是否為總公司");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("公司名稱");
            entity.Property(e => e.OverStatement)
                .HasComment("加班月結日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ParentCompanyId)
                .HasComment("上層公司代碼")
                .HasColumnName("ParentCompany_ID");
        });

        modelBuilder.Entity<CompanyDatum>(entity =>
        {
            entity.HasKey(e => e.CompanyId);

            entity.Property(e => e.CompanyId)
                .ValueGeneratedNever()
                .HasComment("公司別代碼");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("公司地址");
            entity.Property(e => e.AddressEn)
                .HasMaxLength(150)
                .HasComment("公司英文地址");
            entity.Property(e => e.BossName)
                .HasMaxLength(15)
                .HasComment("負責人姓名");
            entity.Property(e => e.Capital)
                .HasMaxLength(15)
                .HasComment("資本額");
            entity.Property(e => e.CompanyFullName)
                .HasMaxLength(100)
                .HasComment("公司全名");
            entity.Property(e => e.CompanyNameEn)
                .HasMaxLength(100)
                .HasComment("公司英文名稱");
            entity.Property(e => e.Fax)
                .HasMaxLength(30)
                .HasComment("公司傳真號碼");
            entity.Property(e => e.FaxArea)
                .HasMaxLength(4)
                .HasComment("公司傳真區碼");
            entity.Property(e => e.HealthNo)
                .HasMaxLength(30)
                .HasComment("健保投保單位代碼");
            entity.Property(e => e.LaborNo)
                .HasMaxLength(30)
                .HasComment("勞保投保單位代碼");
            entity.Property(e => e.LogoPath).HasComment("公司Logo檔路徑");
            entity.Property(e => e.Memo)
                .HasMaxLength(200)
                .HasComment("公司說明");
            entity.Property(e => e.RegisterDate).HasComment("公司設立日期");
            entity.Property(e => e.Tel)
                .HasMaxLength(30)
                .HasComment("公司電話");
            entity.Property(e => e.TelArea)
                .HasMaxLength(4)
                .HasComment("公司電話區碼");
            entity.Property(e => e.UnifiedNo)
                .HasMaxLength(10)
                .HasComment("統一編號");
            entity.Property(e => e.WebSite)
                .HasMaxLength(30)
                .HasComment("公司網址");

            entity.HasOne(d => d.Company).WithOne(p => p.CompanyDatum)
                .HasForeignKey<CompanyDatum>(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyData_Company");
        });

        modelBuilder.Entity<CompanyEmpAmount>(entity =>
        {
            entity.ToTable("CompanyEmpAmount");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpAmount).HasComment("編制員額");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Memo)
                .HasMaxLength(200)
                .HasComment("說明");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyEmpAmounts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyEmpAmount_Company");
        });

        modelBuilder.Entity<CompanyHealthAdd>(entity =>
        {
            entity.ToTable("CompanyHealthAdd");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.CompanyRate).HasComment("公司提撥率");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(100)
                .HasComment("表單編號");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.InsureSource)
                .HasMaxLength(1)
                .HasComment("投保來源");
            entity.Property(e => e.Month)
                .HasMaxLength(2)
                .HasComment("月份");
            entity.Property(e => e.PartTimeSalary).HasComment("兼職所得");
            entity.Property(e => e.TaxMoney).HasComment("應稅金額");
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .HasComment("年度");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyHealthAdds)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyHealthAdd_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.CompanyHealthAdds)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyHealthAdd_User");
        });

        modelBuilder.Entity<CompanyInsure>(entity =>
        {
            entity.ToTable("CompanyInsure");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount).HasComment("金額");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.Dlidl)
                .HasComment("員工別代碼")
                .HasColumnName("DLIDL");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyInsure_Company");

            entity.HasOne(d => d.Cost).WithMany(p => p.CompanyInsures)
                .HasForeignKey(d => d.CostId)
                .HasConstraintName("FK_CompanyInsure_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.CompanyInsures)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_CompanyInsure_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.CompanyInsures)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_CompanyInsure_EmpData");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.CompanyInsures)
                .HasForeignKey(d => d.SalaryItemId)
                .HasConstraintName("FK_CompanyInsure_SalaryItem");
        });

        modelBuilder.Entity<CompanyUser>(entity =>
        {
            entity.ToTable("CompanyUser");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.DutyTypeId)
                .HasComment("出勤類別代碼")
                .HasColumnName("DutyType_ID");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別代碼")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.UserId)
                .HasComment("使用者代碼")
                .HasColumnName("User_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyUsers)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyUser_Company");

            entity.HasOne(d => d.DutyType).WithMany(p => p.CompanyUserDutyTypes)
                .HasForeignKey(d => d.DutyTypeId)
                .HasConstraintName("FK_CompanyUser_SalaryType1");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.CompanyUserSalaryTypes)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_CompanyUser_SalaryType");

            entity.HasOne(d => d.User).WithMany(p => p.CompanyUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyUser_User");
        });

        modelBuilder.Entity<Competency>(entity =>
        {
            entity.ToTable("Competency");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Competency").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.BehaviorIndicator).HasComment("行為指標");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職能代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CompetencyDesc).HasComment("職能定義");
            entity.Property(e => e.CompetencyGroupId).HasComment("職能職組識別碼");
            entity.Property(e => e.CompetencyLevelId).HasComment("職能層級識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DevelopmentOther).HasComment("其他發展");
            entity.Property(e => e.DevelopmentPlan).HasComment("發展計畫");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職能名稱");
            entity.Property(e => e.Sort).HasComment("排序");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Competencies)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Competency_Company");

            entity.HasOne(d => d.CompetencyGroup).WithMany(p => p.Competencies)
                .HasForeignKey(d => d.CompetencyGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Competency_CompetencyGroup");

            entity.HasOne(d => d.CompetencyLevel).WithMany(p => p.Competencies)
                .HasForeignKey(d => d.CompetencyLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Competency_CompetencyLevel");
        });

        modelBuilder.Entity<CompetencyGroup>(entity =>
        {
            entity.ToTable("CompetencyGroup");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_CompetencyGroup").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職能職組代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.GroupType).HasComment("職能職組類別(10=管理職能/20=專業職能/30=核心與政策職能)");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職能職組名稱");
            entity.Property(e => e.Sort).HasComment("排序");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.CompetencyGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompetencyGroup_Company");
        });

        modelBuilder.Entity<CompetencyLevel>(entity =>
        {
            entity.ToTable("CompetencyLevel");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_CompetencyLevel").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職能層級代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職能層級名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.CompetencyLevels)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompetencyLevel_Company");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CONTRACT");

            entity.ToTable("Contract");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("合約名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Contract_Company");
        });

        modelBuilder.Entity<Cost>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_COST");

            entity.ToTable("Cost");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Cost").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("費用別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("費用別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Costs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cost_Company");
        });

        modelBuilder.Entity<CostCenter>(entity =>
        {
            entity.ToTable("CostCenter");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CostCenterStdId).HasComment("成本中心識別碼");
            entity.Property(e => e.CostCenterType)
                .HasMaxLength(1)
                .HasComment("成本中心類別");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("部門代碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.CostCenterStd).WithMany(p => p.CostCenters)
                .HasForeignKey(d => d.CostCenterStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CostCenter_CostCenterStd");

            entity.HasOne(d => d.Dept).WithMany(p => p.CostCenters)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CostCenter_Dept");
        });

        modelBuilder.Entity<CostCenterStd>(entity =>
        {
            entity.ToTable("CostCenterStd");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("成本中心代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("成本中心名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.CostCenterStds)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CostCenterStd_Company");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("Currency");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("date");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CurrencyBase).HasComment("本位幣");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("date");
            entity.Property(e => e.InsureBase).HasComment("保險管理專用貨幣");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Scale).HasComment("計算小數位數");

            entity.HasOne(d => d.Company).WithMany(p => p.Currencies)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Currency_Company");
        });

        modelBuilder.Entity<DeliveryDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Cvdate)
                .HasComment("送CV日期")
                .HasColumnType("datetime")
                .HasColumnName("CVDate");
            entity.Property(e => e.DeliveryDate)
                .HasComment("送件日期")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryObjectId)
                .HasComment("送件對象")
                .HasColumnName("DeliveryObject_ID");
            entity.Property(e => e.DeliveryReplyId)
                .HasComment("送件回覆")
                .HasColumnName("DeliveryReply_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasComment("說明");
            entity.Property(e => e.ExpatriateBegin)
                .HasComment("派駐日期起")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpatriateEnd)
                .HasComment("派駐日期迄")
                .HasColumnType("datetime");
            entity.Property(e => e.MonthSalary).HasComment("成交月薪(未稅)");
            entity.Property(e => e.QuotedPrice).HasComment("報價月薪");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");
            entity.Property(e => e.RecruitJobId)
                .HasComment("招募職缺")
                .HasColumnName("RecruitJob_ID");
            entity.Property(e => e.ReplyDate)
                .HasComment("結案日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.DeliveryObject).WithMany(p => p.DeliveryData)
                .HasForeignKey(d => d.DeliveryObjectId)
                .HasConstraintName("FK_DeliveryData_DeliveryObject");

            entity.HasOne(d => d.DeliveryReply).WithMany(p => p.DeliveryData)
                .HasForeignKey(d => d.DeliveryReplyId)
                .HasConstraintName("FK_DeliveryData_ErmOption");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.DeliveryData)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryData_RecruitData");

            entity.HasOne(d => d.RecruitJob).WithMany(p => p.DeliveryData)
                .HasForeignKey(d => d.RecruitJobId)
                .HasConstraintName("FK_DeliveryData_RecruitJob");
        });

        modelBuilder.Entity<DeliveryDetail>(entity =>
        {
            entity.ToTable("DeliveryDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DeliveryDataId)
                .HasComment("送件紀錄ID")
                .HasColumnName("DeliveryData_ID");
            entity.Property(e => e.DescDate)
                .HasComment("送件追蹤日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasComment("說明");

            entity.HasOne(d => d.DeliveryData).WithMany(p => p.DeliveryDetails)
                .HasForeignKey(d => d.DeliveryDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryDetail_DeliveryData");
        });

        modelBuilder.Entity<DeliveryObject>(entity =>
        {
            entity.ToTable("DeliveryObject");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址");
            entity.Property(e => e.BossName)
                .HasMaxLength(50)
                .HasComment("負責人");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .HasComment("公司名稱");
            entity.Property(e => e.Fax)
                .HasMaxLength(20)
                .HasComment("傳真號碼");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.Tel)
                .HasMaxLength(20)
                .HasComment("電話號碼");
            entity.Property(e => e.UnifiedNo)
                .HasMaxLength(10)
                .HasComment("統一編號");
            entity.Property(e => e.WebSite)
                .HasMaxLength(60)
                .HasComment("網址");

            entity.HasOne(d => d.Company).WithMany(p => p.DeliveryObjects)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryObject_Company");
        });

        modelBuilder.Entity<DeliveryRecord>(entity =>
        {
            entity.ToTable("DeliveryRecord");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DeliveryDate)
                .HasComment("送件日期")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryObject)
                .HasMaxLength(100)
                .HasComment("送件對象");
            entity.Property(e => e.DeliveryReply)
                .HasMaxLength(2)
                .HasComment("送件回覆");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasComment("說明");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.ExpatriateBegin)
                .HasComment("派駐日期起")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpatriateEnd)
                .HasComment("派駐日期迄")
                .HasColumnType("datetime");
            entity.Property(e => e.ReplyDate)
                .HasComment("回覆日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DeliveryRecords)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryRecord_EmpData");
        });

        modelBuilder.Entity<DeliveryUpload>(entity =>
        {
            entity.ToTable("DeliveryUpload");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeliveryDataId)
                .HasComment("送件紀錄ID")
                .HasColumnName("DeliveryData_ID");
            entity.Property(e => e.FileName)
                .HasMaxLength(20)
                .HasComment("檔案名稱");
            entity.Property(e => e.Href)
                .HasMaxLength(200)
                .HasComment("路徑");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.DeliveryUploads)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_DeliveryUpload_User");

            entity.HasOne(d => d.DeliveryData).WithMany(p => p.DeliveryUploads)
                .HasForeignKey(d => d.DeliveryDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryUpload_DeliveryData");
        });

        modelBuilder.Entity<DeliveryWindow>(entity =>
        {
            entity.ToTable("DeliveryWindow");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(60)
                .HasComment("聯絡人emial");
            entity.Property(e => e.ContactMobile)
                .HasMaxLength(20)
                .HasComment("聯絡人手機");
            entity.Property(e => e.ContactName)
                .HasMaxLength(50)
                .HasComment("聯絡窗口");
            entity.Property(e => e.ContactOther)
                .HasMaxLength(100)
                .HasComment("其他聯絡方式");
            entity.Property(e => e.ContactTel)
                .HasMaxLength(20)
                .HasComment("聯絡人電話");
            entity.Property(e => e.DeliveryObjectId)
                .HasComment("送件對象")
                .HasColumnName("DeliveryObject_ID");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.DeliveryObject).WithMany(p => p.DeliveryWindows)
                .HasForeignKey(d => d.DeliveryObjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeliveryWindow_DeliveryObject");
        });

        modelBuilder.Entity<Dept>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DEPT");

            entity.ToTable("Dept");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Dept").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("單位代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptAbbr)
                .HasMaxLength(500)
                .HasComment("單位簡稱");
            entity.Property(e => e.DeptContentId).HasComment("所屬職系");
            entity.Property(e => e.DeptNameEn)
                .HasMaxLength(500)
                .HasComment("單位英文名稱");
            entity.Property(e => e.DeptType).HasComment("單位類別(一級單位=10/二級單位=20/其他單位=30)");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasComment("單位描述");
            entity.Property(e => e.Duties).HasComment("職掌");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.ManagerEmpDataId).HasComment("單位主管員工代碼");
            entity.Property(e => e.MergedDeptId).HasComment("合併的主單位");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasComment("單位名稱");
            entity.Property(e => e.ParentDeptId).HasComment("上層部門代碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Depts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Dept_Company");

            entity.HasOne(d => d.DeptContent).WithMany(p => p.Depts)
                .HasForeignKey(d => d.DeptContentId)
                .HasConstraintName("FK_Dept_DeptContent");

            entity.HasOne(d => d.ManagerEmpData).WithMany(p => p.Depts)
                .HasForeignKey(d => d.ManagerEmpDataId)
                .HasConstraintName("FK_Dept_ManagerEmpData");

            entity.HasOne(d => d.MergedDept).WithMany(p => p.InverseMergedDept)
                .HasForeignKey(d => d.MergedDeptId)
                .HasConstraintName("FK_Dept_MergedDept");

            entity.HasOne(d => d.ParentDept).WithMany(p => p.InverseParentDept)
                .HasForeignKey(d => d.ParentDeptId)
                .HasConstraintName("FK_Dept_ParentDept");
        });

        modelBuilder.Entity<DeptChange>(entity =>
        {
            entity.ToTable("DeptChange");

            entity.HasIndex(e => e.FormNo, "UX_DeptChange_FormNo").IsUnique();

            entity.HasIndex(e => e.FormNoEss, "UX_DeptChange_FormNoEss").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.ApplyDate).HasComment("申請日期");
            entity.Property(e => e.ApplyUserEssId).HasComment("ESS申請人");
            entity.Property(e => e.ApplyUserId).HasComment("申請人");
            entity.Property(e => e.ApprovedDate).HasComment("核准日期");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(500)
                .HasComment("異動原因說明");
            entity.Property(e => e.ChangeResult)
                .HasMaxLength(500)
                .HasComment("異動結果");
            entity.Property(e => e.ChangeStatus).HasComment("異動狀態(1=已更新/0=尚未更新)");
            entity.Property(e => e.ChangeWay)
                .HasMaxLength(1)
                .HasComment("異動方式(m=手動/a=自動)");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptAbbr)
                .HasMaxLength(500)
                .HasComment("單位簡稱");
            entity.Property(e => e.DeptChangeType)
                .HasMaxLength(50)
                .HasComment("單位異動類別(manager=主管異動/rename=更名/merged=合併/dissolve=裁撤/ordinary=一般異動)");
            entity.Property(e => e.DeptContentId).HasComment("所屬職系");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.DeptNameEn)
                .HasMaxLength(500)
                .HasComment("單位英文名稱");
            entity.Property(e => e.DeptType).HasComment("單位類別(一級單位=10/二級單位=20/其他單位=30)");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasComment("單位描述");
            entity.Property(e => e.Duties).HasComment("職掌");
            entity.Property(e => e.EmpChangeFormNo)
                .HasMaxLength(50)
                .HasComment("員工異動申請單號");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.ExecutionDate).HasComment("異動生效日");
            entity.Property(e => e.FormNo)
                .HasMaxLength(50)
                .HasComment("表單編號");
            entity.Property(e => e.FormNoEss)
                .HasMaxLength(50)
                .HasComment("ESS申請單號");
            entity.Property(e => e.ManagerEmpDataId).HasComment("單位主管員工代碼");
            entity.Property(e => e.Memo).HasComment("備註");
            entity.Property(e => e.MergedDeptId).HasComment("併入單位識別碼");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasComment("單位名稱");
            entity.Property(e => e.NewBeginDate).HasComment("生效日(異動後)");
            entity.Property(e => e.NewDeptAbbr)
                .HasMaxLength(500)
                .HasComment("單位簡稱(異動後)");
            entity.Property(e => e.NewDeptContentId).HasComment("所屬職系(異動後)");
            entity.Property(e => e.NewDeptNameEn)
                .HasMaxLength(500)
                .HasComment("單位英文名稱(異動後)");
            entity.Property(e => e.NewDeptType).HasComment("單位類別(一級單位=10/二級單位=20/其他單位=30)(異動後)");
            entity.Property(e => e.NewDescription)
                .HasMaxLength(500)
                .HasComment("單位描述(異動後)");
            entity.Property(e => e.NewDuties).HasComment("職掌(異動後)");
            entity.Property(e => e.NewEndDate).HasComment("到期日(異動後)");
            entity.Property(e => e.NewManagerEmpDataId).HasComment("單位主管員工代碼(異動後)");
            entity.Property(e => e.NewName)
                .HasMaxLength(500)
                .HasComment("單位名稱(異動後)");
            entity.Property(e => e.NewParentDeptId).HasComment("上層部門代碼(異動後)");
            entity.Property(e => e.ParentDeptId).HasComment("上層部門代碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.ApplyUserEss).WithMany(p => p.DeptChangeApplyUserEsses)
                .HasForeignKey(d => d.ApplyUserEssId)
                .HasConstraintName("FK_DeptChange_EmpData");

            entity.HasOne(d => d.ApplyUser).WithMany(p => p.DeptChanges)
                .HasForeignKey(d => d.ApplyUserId)
                .HasConstraintName("FK_DeptChange_ApplyUser");

            entity.HasOne(d => d.Company).WithMany(p => p.DeptChanges)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptChange_Company");

            entity.HasOne(d => d.DeptContent).WithMany(p => p.DeptChangeDeptContents)
                .HasForeignKey(d => d.DeptContentId)
                .HasConstraintName("FK_DeptChange_DeptContent");

            entity.HasOne(d => d.Dept).WithMany(p => p.DeptChangeDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptChange_Dept");

            entity.HasOne(d => d.ManagerEmpData).WithMany(p => p.DeptChangeManagerEmpData)
                .HasForeignKey(d => d.ManagerEmpDataId)
                .HasConstraintName("FK_DeptChange_ManagerEmpData");

            entity.HasOne(d => d.MergedDept).WithMany(p => p.DeptChangeMergedDepts)
                .HasForeignKey(d => d.MergedDeptId)
                .HasConstraintName("FK_DeptChange_MergedDept");

            entity.HasOne(d => d.NewDeptContent).WithMany(p => p.DeptChangeNewDeptContents)
                .HasForeignKey(d => d.NewDeptContentId)
                .HasConstraintName("FK_DeptChange_DeptContentAfter");

            entity.HasOne(d => d.NewManagerEmpData).WithMany(p => p.DeptChangeNewManagerEmpData)
                .HasForeignKey(d => d.NewManagerEmpDataId)
                .HasConstraintName("FK_DeptChange_ManagerEmpDataAfter");

            entity.HasOne(d => d.NewParentDept).WithMany(p => p.DeptChangeNewParentDepts)
                .HasForeignKey(d => d.NewParentDeptId)
                .HasConstraintName("FK_DeptChange_ParentDeptAfter");

            entity.HasOne(d => d.ParentDept).WithMany(p => p.DeptChangeParentDepts)
                .HasForeignKey(d => d.ParentDeptId)
                .HasConstraintName("FK_DeptChange_ParentDept");
        });

        modelBuilder.Entity<DeptContent>(entity =>
        {
            entity.ToTable("DeptContent");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_DeptContent").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.DeptContents)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptContent_Company");
        });

        modelBuilder.Entity<DeptJob>(entity =>
        {
            entity.HasKey(e => new { e.DeptId, e.JobTitleId, e.JobFunctionId });

            entity.ToTable("DeptJob");

            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.Allocation).HasComment("分配人數");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.JobDutie).HasComment("工作職掌");
            entity.Property(e => e.Suggestion).HasComment("其他發展建議");
            entity.Property(e => e.TranningCertified).HasComment("訓練與認證");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.DeptJobs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJob_Company");

            entity.HasOne(d => d.Dept).WithMany(p => p.DeptJobs)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJob_Dept");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.DeptJobs)
                .HasForeignKey(d => d.JobFunctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJob_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.DeptJobs)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJob_JobTitle");
        });

        modelBuilder.Entity<DeptJobCompetency>(entity =>
        {
            entity.ToTable("DeptJobCompetency");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CompetencyId).HasComment("職能識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Competency).WithMany(p => p.DeptJobCompetencies)
                .HasForeignKey(d => d.CompetencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobCompetency_Competency");

            entity.HasOne(d => d.DeptJob).WithMany(p => p.DeptJobCompetencies)
                .HasForeignKey(d => new { d.DeptId, d.JobTitleId, d.JobFunctionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobCompetency_DeptJob");
        });

        modelBuilder.Entity<DeptJobDutyOfEmployee>(entity =>
        {
            entity.ToTable("DeptJobDutyOfEmployee");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DeptJobDutyOfEmployees)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobDutyOfEmployee_EmpData");

            entity.HasOne(d => d.DeptJob).WithMany(p => p.DeptJobDutyOfEmployees)
                .HasForeignKey(d => new { d.DeptId, d.JobTitleId, d.JobFunctionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobDutyOfEmployee_DeptJob");
        });

        modelBuilder.Entity<DeptJobKnowledgeSkill>(entity =>
        {
            entity.ToTable("DeptJobKnowledgeSkill");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.KnowledgeSkillId).HasComment("知識技能識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.KnowledgeSkill).WithMany(p => p.DeptJobKnowledgeSkills)
                .HasForeignKey(d => d.KnowledgeSkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobKnowledgeSkill_KnowledgeSkill");

            entity.HasOne(d => d.DeptJob).WithMany(p => p.DeptJobKnowledgeSkills)
                .HasForeignKey(d => new { d.DeptId, d.JobTitleId, d.JobFunctionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobKnowledgeSkill_DeptJob");
        });

        modelBuilder.Entity<DeptJobRequire>(entity =>
        {
            entity.ToTable("DeptJobRequire");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.QualificationsDetailId).HasComment("資格要求識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.QualificationsDetail).WithMany(p => p.DeptJobRequires)
                .HasForeignKey(d => d.QualificationsDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobRequire_QualificationsDetail");

            entity.HasOne(d => d.DeptJob).WithMany(p => p.DeptJobRequires)
                .HasForeignKey(d => new { d.DeptId, d.JobTitleId, d.JobFunctionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptJobRequire_DeptJob");
        });

        modelBuilder.Entity<DeptManning>(entity =>
        {
            entity.ToTable("DeptManning");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.EmpAmount).HasComment("單位編制員額");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.DeptMannings)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptManning_Company");

            entity.HasOne(d => d.Dept).WithMany(p => p.DeptMannings)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptManning_Dept");
        });

        modelBuilder.Entity<DeptManningDetail>(entity =>
        {
            entity.ToTable("DeptManningDetail");

            entity.HasIndex(e => new { e.DeptManningId, e.JobTitleId }, "UX_DeptManningDetail").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptManningId).HasComment("單位職稱編制識別碼");
            entity.Property(e => e.EmpAmount).HasComment("編制員額");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.DeptManning).WithMany(p => p.DeptManningDetails)
                .HasForeignKey(d => d.DeptManningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptManningDetail_DeptManning");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.DeptManningDetails)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeptManningDetail_JobTitle");
        });

        modelBuilder.Entity<Disability>(entity =>
        {
            entity.ToTable("Disability");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Disability").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("身心障礙別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("身心障礙別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.WebHrClassCode)
                .HasMaxLength(50)
                .HasComment("WebHr類別代碼");
            entity.Property(e => e.WebHrClassName)
                .HasMaxLength(50)
                .HasComment("WebHr類別名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Disabilities)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Disability_Company");
        });

        modelBuilder.Entity<DutyCard>(entity =>
        {
            entity.ToTable("DutyCard");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否/e:異常)");
            entity.Property(e => e.BatchNo).HasComment("批次識別值");
            entity.Property(e => e.CardNo)
                .HasMaxLength(12)
                .HasComment("卡號");
            entity.Property(e => e.CheckFlag)
                .HasMaxLength(1)
                .HasComment("檢查註記");
            entity.Property(e => e.ClockInReason)
                .HasMaxLength(1)
                .HasComment("0:正常刷卡/1:忘記刷卡/2:忘記帶卡");
            entity.Property(e => e.ClockInTime)
                .HasComment("刷卡時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ClockInType)
                .HasMaxLength(1)
                .HasComment("轉入方式(1程式2ESS線上打卡3匯入E補刷卡申請)");
            entity.Property(e => e.ClockInWay)
                .HasMaxLength(2)
                .HasComment("進出別(01:上班/02:下班)");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DataFrom).HasMaxLength(1);
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo).HasMaxLength(15);
            entity.Property(e => e.Lat).HasMaxLength(100);
            entity.Property(e => e.Lng).HasMaxLength(100);
            entity.Property(e => e.Reason)
                .HasMaxLength(200)
                .HasComment("說明");
            entity.Property(e => e.RelayId).HasColumnName("Relay_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.DutyCardApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_DutyCard_EmpData1");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyCards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCard_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.DutyCards)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCard_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyCardEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCard_EmpData");

            entity.HasOne(d => d.Relay).WithMany(p => p.DutyCards)
                .HasForeignKey(d => d.RelayId)
                .HasConstraintName("FK_DutyCard_DutyCardRelay");
        });

        modelBuilder.Entity<DutyCardBatch>(entity =>
        {
            entity.ToTable("DutyCardBatch");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.ExcuteDate).HasColumnType("datetime");
            entity.Property(e => e.Path).HasMaxLength(200);

            entity.HasOne(d => d.Company).WithMany(p => p.DutyCardBatches)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCardBatch_Company");
        });

        modelBuilder.Entity<DutyCardRelay>(entity =>
        {
            entity.ToTable("DutyCardRelay");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否/e:異常)");
            entity.Property(e => e.CardNo).HasMaxLength(12);
            entity.Property(e => e.CheckFlag)
                .HasMaxLength(1)
                .HasComment("檢查註記");
            entity.Property(e => e.ClockInReason)
                .HasMaxLength(1)
                .HasComment("0:正常刷卡/1:忘記刷卡/2:忘記帶卡");
            entity.Property(e => e.ClockInTime)
                .HasComment("刷卡時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ClockInType).HasMaxLength(1);
            entity.Property(e => e.ClockInWay)
                .HasMaxLength(2)
                .HasComment("進出別(01:上班/02:下班)");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DataFrom).HasMaxLength(1);
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Failure).HasComment("是否破棄");
            entity.Property(e => e.FormNo).HasMaxLength(15);
            entity.Property(e => e.Lat).HasMaxLength(100);
            entity.Property(e => e.Lng).HasMaxLength(100);
            entity.Property(e => e.Reason).HasMaxLength(100);
            entity.Property(e => e.SignEmpDataId).HasColumnName("SignEmpData_ID");
            entity.Property(e => e.SignStatus).HasComment("簽核狀態 0:已送出 1:簽核中 2:已核准 3:退回 9:取消");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.DutyCardRelayApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_DutyCardRelay_EmpData1");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyCardRelays)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCardRelay_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyCardRelayEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyCardRelay_EmpData");
        });

        modelBuilder.Entity<DutyFormat>(entity =>
        {
            entity.ToTable("DutyFormat");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginTime)
                .HasMaxLength(8)
                .HasComment("開始時間");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.DutyDesc)
                .HasMaxLength(20)
                .HasComment("欄位說明");
            entity.Property(e => e.DutyOrder).HasComment("順序");
            entity.Property(e => e.EndTime)
                .HasMaxLength(8)
                .HasComment("結束時間");
            entity.Property(e => e.IgnoreTime).HasComment("忽略重複刷卡時間");
            entity.Property(e => e.LinkFieldName)
                .HasMaxLength(30)
                .HasComment("轉入欄位名稱");
            entity.Property(e => e.OffWayCode)
                .HasMaxLength(50)
                .HasComment("下班代碼");
            entity.Property(e => e.OnWayCode)
                .HasMaxLength(50)
                .HasComment("上班代碼");
            entity.Property(e => e.TextFormat)
                .HasMaxLength(30)
                .HasComment("資料格式");
            entity.Property(e => e.TextLength).HasComment("資料長度");
            entity.Property(e => e.TrimmingTime).HasComment("依班別時間往前調整小時數");
            entity.Property(e => e.WayType)
                .HasMaxLength(2)
                .HasComment("轉入種類");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyFormats)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyFormat_Company");
        });

        modelBuilder.Entity<DutyMonth>(entity =>
        {
            entity.ToTable("DutyMonth");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Absalary)
                .HasComment("有薪假(時薪)")
                .HasColumnName("ABSalary");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("月工時名稱");
            entity.Property(e => e.Otsalary)
                .HasComment("加班費(時薪)")
                .HasColumnName("OTSalary");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyMonths)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyMonth_Company");
        });

        modelBuilder.Entity<DutyMonthCycle>(entity =>
        {
            entity.ToTable("DutyMonthCycle");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立人員")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.PayFlag).HasComment("已付款註記");
            entity.Property(e => e.StandardHours).HasComment("固定時數");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyMonthCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyMonthCycle_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.DutyMonthCycleCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyMonthCycle_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyMonthCycles)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_DutyMonthCycle_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.DutyMonthCycleUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_DutyMonthCycle_User1");
        });

        modelBuilder.Entity<DutyMonthResult>(entity =>
        {
            entity.ToTable("DutyMonthResult");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbA)
                .HasComment("全薪假")
                .HasColumnName("AB_A");
            entity.Property(e => e.AbH)
                .HasComment("半薪假")
                .HasColumnName("AB_H");
            entity.Property(e => e.AbN)
                .HasComment("無薪假")
                .HasColumnName("AB_N");
            entity.Property(e => e.Absalary)
                .HasComment("有薪假(時薪)")
                .HasColumnName("ABSalary");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.DutyR).HasComment("實際出勤時數");
            entity.Property(e => e.DutyS).HasComment("應出勤時數");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.Ot)
                .HasComment("加班時數")
                .HasColumnName("OT");
            entity.Property(e => e.Otsalary)
                .HasComment("加班費(時薪)")
                .HasColumnName("OTSalary");
            entity.Property(e => e.PayFlag).HasComment("已付款註記");
            entity.Property(e => e.SalaryHours).HasComment("計薪時數");
            entity.Property(e => e.StandardHours).HasComment("固定時數");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.DutyMonthResultCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_DutyMonthResult_User");

            entity.HasOne(d => d.Dept).WithMany(p => p.DutyMonthResults)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_DutyMonthResult_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyMonthResults)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_DutyMonthResult_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.DutyMonthResultUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_DutyMonthResult_User1");
        });

        modelBuilder.Entity<DutyRecord>(entity =>
        {
            entity.ToTable("DutyRecord");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CardNo)
                .HasMaxLength(12)
                .HasComment("卡號");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Flag)
                .HasMaxLength(1)
                .HasComment("註記");
            entity.Property(e => e.InTime)
                .HasComment("刷進時間")
                .HasColumnType("datetime");
            entity.Property(e => e.OutTime)
                .HasComment("刷出時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Reason)
                .HasMaxLength(1)
                .HasComment("原因");

            entity.HasOne(d => d.Company).WithMany(p => p.DutyRecords)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyRecord_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.DutyRecords)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyRecord_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyRecords)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DutyRecord_EmpData");
        });

        modelBuilder.Entity<DutyResult>(entity =>
        {
            entity.ToTable("DutyResult");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.ApprovedFlag).HasComment("核准註記");
            entity.Property(e => e.Awl)
                .HasComment("曠職轉假單")
                .HasColumnName("AWL");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ClassEndTime)
                .HasMaxLength(5)
                .HasComment("班別結束時間");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.ClassStartTime)
                .HasMaxLength(5)
                .HasComment("班別起始時間");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.DutyAmount).HasComment("加班或請假時數");
            entity.Property(e => e.EarlyLeaveTime).HasComment("早退時間");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FlexibleTime).HasComment("彈性上班時間");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.H1).HasComment("免稅加班時數");
            entity.Property(e => e.H2).HasComment("免稅加班時數");
            entity.Property(e => e.H3).HasComment("免稅加班時數");
            entity.Property(e => e.H4).HasComment("免稅加班時數");
            entity.Property(e => e.H5).HasComment("免稅加班時數");
            entity.Property(e => e.InTime)
                .HasComment("刷進時間")
                .HasColumnType("datetime");
            entity.Property(e => e.LateTime).HasComment("遲到時間");
            entity.Property(e => e.OffType)
                .HasMaxLength(1)
                .HasComment("休假類別");
            entity.Property(e => e.OutTime)
                .HasComment("刷出時間")
                .HasColumnType("datetime");
            entity.Property(e => e.PayFlag)
                .HasMaxLength(1)
                .HasComment("已付款註記");
            entity.Property(e => e.Rate1).HasComment("各級加班費率");
            entity.Property(e => e.Rate2).HasComment("各級加班費率");
            entity.Property(e => e.Rate3).HasComment("各級加班費率");
            entity.Property(e => e.Rate4).HasComment("各級加班費率");
            entity.Property(e => e.Rate5).HasComment("各級加班費率");
            entity.Property(e => e.RestAmount).HasComment("補休時數");
            entity.Property(e => e.ResultType)
                .HasMaxLength(10)
                .HasComment("比對結果類別");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.Th1)
                .HasComment("應稅加班時數")
                .HasColumnName("TH1");
            entity.Property(e => e.Th2)
                .HasComment("應稅加班時數")
                .HasColumnName("TH2");
            entity.Property(e => e.Th3)
                .HasComment("應稅加班時數")
                .HasColumnName("TH3");
            entity.Property(e => e.Th4)
                .HasComment("應稅加班時數")
                .HasColumnName("TH4");
            entity.Property(e => e.Th5)
                .HasComment("應稅加班時數")
                .HasColumnName("TH5");
            entity.Property(e => e.TimeChar)
                .HasMaxLength(2880)
                .HasComment("時間字串");
            entity.Property(e => e.WorkBuffer).HasComment("上班緩衝時間");
            entity.Property(e => e.WorkFlag).HasComment("當日是否需工作");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.Absent).WithMany(p => p.DutyResults)
                .HasForeignKey(d => d.AbsentId)
                .HasConstraintName("FK_DutyResult_Absent");

            entity.HasOne(d => d.Class).WithMany(p => p.DutyResults)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_DutyResult_Class");

            entity.HasOne(d => d.Dept).WithMany(p => p.DutyResults)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_DutyResult_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.DutyResults)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_DutyResult_EmpData");
        });

        modelBuilder.Entity<Education>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EDUCATION");

            entity.ToTable("Education");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Education").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("教育程度代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("教育程度名稱");
            entity.Property(e => e.PmScore)
                .HasComment("計分(-99.99~99.99)")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Educations)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Education_Company");
        });

        modelBuilder.Entity<Email>(entity =>
        {
            entity.ToTable("Email");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期時間")
                .HasColumnType("datetime");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .HasComment("收件者Email");
            entity.Property(e => e.EmailSource)
                .HasMaxLength(50)
                .HasComment("信件來源");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.MailContent).HasComment("內容");
            entity.Property(e => e.NotifyUid)
                .HasComment("寄送通知識別UID")
                .HasColumnName("NotifyUId");
            entity.Property(e => e.PayCycleId)
                .HasComment("計薪批號ID")
                .HasColumnName("PayCycle_ID");
            entity.Property(e => e.Recipient)
                .HasMaxLength(50)
                .HasComment("收件者");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.RetryCount).HasComment("重寄次數");
            entity.Property(e => e.SendDate)
                .HasComment("發送日期時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("狀態(0:未發送/1:發送成功/99:發送失敗)");
            entity.Property(e => e.Subject)
                .HasMaxLength(100)
                .HasComment("主旨");
        });

        modelBuilder.Entity<EmailUpload>(entity =>
        {
            entity.ToTable("EmailUpload");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EmailId)
                .HasComment("Email識別碼")
                .HasColumnName("Email_ID");
            entity.Property(e => e.FileData).HasComment("附件檔案");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .HasComment("檔案名稱");
            entity.Property(e => e.Ordering).HasComment("順序");

            entity.HasOne(d => d.Email).WithMany(p => p.EmailUploads)
                .HasForeignKey(d => d.EmailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmailUpload_Email");
        });

        modelBuilder.Entity<EmpAbsent>(entity =>
        {
            entity.ToTable("EmpAbsent");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentAmount).HasComment("請假時數");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.AbsentReason)
                .HasMaxLength(200)
                .HasComment("請假事由");
            entity.Property(e => e.AgentEmpDataId)
                .HasComment("代理人員工代碼")
                .HasColumnName("AgentEmpData_ID");
            entity.Property(e => e.Amt).HasComment("金額");
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否/e:異常)");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckFlag).HasComment("是否檢核");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.FlexibleTime).HasComment("彈性上班時間");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.PayFlag)
                .HasMaxLength(1)
                .HasComment("已付款註記");
            entity.Property(e => e.RelayId).HasColumnName("Relay_ID");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.Absent).WithMany(p => p.EmpAbsents)
                .HasForeignKey(d => d.AbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsent_Absent");

            entity.HasOne(d => d.AgentEmpData).WithMany(p => p.EmpAbsentAgentEmpData)
                .HasForeignKey(d => d.AgentEmpDataId)
                .HasConstraintName("FK_EmpAbsent_EmpData1");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.EmpAbsentApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_EmpAbsent_EmpData2");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpAbsentEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsent_EmpData");

            entity.HasOne(d => d.Relay).WithMany(p => p.EmpAbsents)
                .HasForeignKey(d => d.RelayId)
                .HasConstraintName("FK_EmpAbsent_EmpAbsentRelay");
        });

        modelBuilder.Entity<EmpAbsentRelay>(entity =>
        {
            entity.ToTable("EmpAbsentRelay");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentAmount).HasComment("請假時數");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.AbsentReason)
                .HasMaxLength(100)
                .HasComment("請假事由");
            entity.Property(e => e.AgentEmpDataId)
                .HasComment("代理人員工代碼")
                .HasColumnName("AgentEmpData_ID");
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否/e:異常)");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Cancel).HasMaxLength(1);
            entity.Property(e => e.CheckFlag).HasComment("是否檢核");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.SignStatus)
                .HasMaxLength(1)
                .HasComment("簽核狀態");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.Absent).WithMany(p => p.EmpAbsentRelays)
                .HasForeignKey(d => d.AbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsentRelay_Absent");

            entity.HasOne(d => d.AgentEmpData).WithMany(p => p.EmpAbsentRelayAgentEmpData)
                .HasForeignKey(d => d.AgentEmpDataId)
                .HasConstraintName("FK_EmpAbsentRelay_EmpData1");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.EmpAbsentRelayApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_EmpAbsentRelay_EmpData2");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpAbsentRelayEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsentRelay_EmpData");
        });

        modelBuilder.Entity<EmpAbsentSignStep>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApprovedDate).HasColumnType("datetime");
            entity.Property(e => e.AssignedDate).HasColumnType("datetime");
            entity.Property(e => e.EmpAbsentRelayId).HasColumnName("EmpAbsentRelay_ID");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");

            entity.HasOne(d => d.EmpAbsentRelay).WithMany(p => p.EmpAbsentSignSteps)
                .HasForeignKey(d => d.EmpAbsentRelayId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsentSignSteps_EmpAbsentRelay");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpAbsentSignSteps)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAbsentSignSteps_EmpData");
        });

        modelBuilder.Entity<EmpAllowance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EmpAllowanceCalculate");

            entity.ToTable("EmpAllowance");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassCategoryCode)
                .HasMaxLength(50)
                .HasColumnName("ClassCategory_Code");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.ExecuteDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(50);

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpAllowances)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpAllowance_EmpData");
        });

        modelBuilder.Entity<EmpAward>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("EmpAward");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.ApprovedNumber)
                .HasMaxLength(100)
                .HasComment("核定文號");
            entity.Property(e => e.Award).HasComment("項");
            entity.Property(e => e.AwardDate)
                .HasMaxLength(10)
                .HasComment("獎懲日期");
            entity.Property(e => e.AwardId).HasComment("獎懲識別碼");
            entity.Property(e => e.Clause)
                .HasMaxLength(10)
                .HasComment("款");
            entity.Property(e => e.Comment)
                .HasMaxLength(50)
                .HasComment("獎懲事由說明");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.Content1)
                .HasMaxLength(50)
                .HasComment("獎懲內容(一)");
            entity.Property(e => e.Content2)
                .HasMaxLength(50)
                .HasComment("獎懲內容(二)");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.Decree)
                .HasMaxLength(100)
                .HasComment("法令依據");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.FileNum)
                .HasMaxLength(50)
                .HasComment("發文編號(檔案代碼)");
            entity.Property(e => e.FileType).HasComment("獎懲條文類別");
            entity.Property(e => e.Item)
                .HasMaxLength(10)
                .HasComment("款");
            entity.Property(e => e.Kind).HasComment("獎懲區分");
            entity.Property(e => e.Num).HasComment("次數");
            entity.Property(e => e.Organ)
                .HasMaxLength(100)
                .HasComment("機關");
            entity.Property(e => e.Reason1).HasComment("獎懲事由(一)");
            entity.Property(e => e.Reason2).HasComment("獎懲事由(二)");
            entity.Property(e => e.Twig)
                .HasMaxLength(10)
                .HasComment("條");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .HasComment("年度");

            entity.HasOne(d => d.AwardNavigation).WithMany(p => p.EmpAwards)
                .HasForeignKey(d => d.AwardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PK_EmpAward_Award");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpAwards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PK_EmpAward_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpAwards)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PK_EmpAward_EmpData");
        });

        modelBuilder.Entity<EmpBank>(entity =>
        {
            entity.ToTable("EmpBank");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.Account)
                .HasMaxLength(20)
                .HasComment("帳號");
            entity.Property(e => e.AccountName)
                .HasMaxLength(30)
                .HasComment("帳戶名稱");
            entity.Property(e => e.BankId).HasComment("銀行識別碼");
            entity.Property(e => e.BranchFisc)
                .HasMaxLength(4)
                .HasComment("銀行代碼")
                .HasColumnName("BranchFISC");
            entity.Property(e => e.BranchNo)
                .HasMaxLength(20)
                .HasComment("分行碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EmpBankOrder).HasComment("順序");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.LimitAmount).HasComment("轉帳金額上限");
            entity.Property(e => e.TransferPercent).HasComment("轉帳比率");
            entity.Property(e => e.TransferType)
                .HasMaxLength(1)
                .HasComment("轉帳方式(1:按金額發放/2:按比率發放)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Bank).WithMany(p => p.EmpBanks)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpBank_Bank");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpBanks)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_EmpBank_EmpData");
        });

        modelBuilder.Entity<EmpBonu>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AdjustBonus).HasComment("應減項目");
            entity.Property(e => e.ApprovedBonus).HasComment("核定績效獎金");
            entity.Property(e => e.BonusAmount).HasComment("績效獎金核發數");
            entity.Property(e => e.BonusAsideRate).HasComment("績效獎金提撥率");
            entity.Property(e => e.BonusH1)
                .HasComment("標準績效獎金(70%)")
                .HasColumnName("Bonus_H1");
            entity.Property(e => e.BonusH2)
                .HasComment("標準績效獎金(30%)")
                .HasColumnName("Bonus_H2");
            entity.Property(e => e.BonusLower).HasComment("獎金權數下限值");
            entity.Property(e => e.BonusTypeId).HasColumnName("BonusType_ID");
            entity.Property(e => e.BonusValue).HasComment("績效指標");
            entity.Property(e => e.BonusYearMonth)
                .HasMaxLength(7)
                .HasComment("獎金年月");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.HireId)
                .HasComment("雇用別代碼")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.Overweight).HasComment("加碼數");
            entity.Property(e => e.RateValue).HasComment("績效參數值");
            entity.Property(e => e.SalaryA)
                .HasComment("本薪")
                .HasColumnName("Salary_A");
            entity.Property(e => e.SalaryB)
                .HasComment("職務加給")
                .HasColumnName("Salary_B");
            entity.Property(e => e.SalaryG)
                .HasComment("業務員提撥標準獎金")
                .HasColumnName("Salary_G");
            entity.Property(e => e.StandardBonus).HasComment("標準績效獎金");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WeightsValue).HasComment("獎金權數");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpBonus)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpBonus_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpBonus)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpBonus_EmpData");

            entity.HasOne(d => d.Hire).WithMany(p => p.EmpBonus)
                .HasForeignKey(d => d.HireId)
                .HasConstraintName("FK_EmpBonus_Hire");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpBonus)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpBonus_JobTitle");
        });

        modelBuilder.Entity<EmpCareer>(entity =>
        {
            entity.ToTable("EmpCareer");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CareerBeginYearMonth)
                .HasMaxLength(7)
                .HasComment("起始年月");
            entity.Property(e => e.CareerEndYearMonth)
                .HasMaxLength(7)
                .HasComment("結束年月");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .HasComment("公司名稱");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasComment("部門名稱");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.JobFunction)
                .HasMaxLength(100)
                .HasComment("職務名稱");
            entity.Property(e => e.MonthSalary).HasComment("每月薪資");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.ResignationReason)
                .HasMaxLength(100)
                .HasComment("離職原因");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.WorkContent).HasComment("工作內容");
            entity.Property(e => e.WorkingYear).HasComment("年資");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpCareers)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpCareer_EmpData");
        });

        modelBuilder.Entity<EmpChange>(entity =>
        {
            entity.ToTable("EmpChange");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplyDate)
                .HasComment("申請日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ApprovedDate)
                .HasComment("核准日期")
                .HasColumnType("datetime");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(500)
                .HasComment("異動原因");
            entity.Property(e => e.ChangeResult)
                .HasMaxLength(500)
                .HasComment("異動結果");
            entity.Property(e => e.ChangeStatus)
                .HasMaxLength(1)
                .HasComment("異動狀態");
            entity.Property(e => e.ChangeWay)
                .HasMaxLength(1)
                .HasComment("異動方式");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpChangeType)
                .HasMaxLength(15)
                .HasComment("員工異動類別");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("備註");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpChanges)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_EmpChange_EmpData");
        });

        modelBuilder.Entity<EmpChangeDetail>(entity =>
        {
            entity.ToTable("EmpChangeDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChangeFlag)
                .HasMaxLength(1)
                .HasComment("異動註記");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(50)
                .HasComment("異動原因");
            entity.Property(e => e.EmpChangeId)
                .HasComment("員工異動主檔代碼")
                .HasColumnName("EmpChange_ID");
            entity.Property(e => e.NewValue)
                .HasMaxLength(50)
                .HasComment("異動後資料");
            entity.Property(e => e.OldValue)
                .HasMaxLength(50)
                .HasComment("原始資料");
            entity.Property(e => e.ValueType)
                .HasMaxLength(8)
                .HasComment("資料類別");

            entity.HasOne(d => d.EmpChange).WithMany(p => p.EmpChangeDetails)
                .HasForeignKey(d => d.EmpChangeId)
                .HasConstraintName("FK_EmpChangeDetail_EmpChange");
        });

        modelBuilder.Entity<EmpChangeItem>(entity =>
        {
            entity.ToTable("EmpChangeItem");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChangeItem)
                .HasMaxLength(15)
                .HasComment("異動項目");
            entity.Property(e => e.EmpChangeId)
                .HasComment("異動員工代碼")
                .HasColumnName("EmpChange_ID");
            entity.Property(e => e.ExpireDate)
                .HasComment("到期日")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmpChange).WithMany(p => p.EmpChangeItems)
                .HasForeignKey(d => d.EmpChangeId)
                .HasConstraintName("FK_EmpChangeItem_EmpChange");
        });

        modelBuilder.Entity<EmpClassChange>(entity =>
        {
            entity.ToTable("EmpClassChange");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Approved).HasComment("核准");
            entity.Property(e => e.BeginTimeAfter)
                .HasComment("調班後開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.BeginTimeBefore)
                .HasComment("調班前開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ClassAfterId)
                .HasComment("調班後班別代碼")
                .HasColumnName("ClassAfter_ID");
            entity.Property(e => e.ClassBeforeId)
                .HasComment("調班前班別代碼")
                .HasColumnName("ClassBefore_ID");
            entity.Property(e => e.ClassChangeType)
                .HasMaxLength(7)
                .HasComment("調班方式(1:班別互調/2:作息互調)");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTimeAfter)
                .HasComment("調班後結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.EndTimeBefor)
                .HasComment("調班前結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");

            entity.HasOne(d => d.ClassAfter).WithMany(p => p.EmpClassChangeClassAfters)
                .HasForeignKey(d => d.ClassAfterId)
                .HasConstraintName("FK_EmpClassChange_Class1");

            entity.HasOne(d => d.ClassBefore).WithMany(p => p.EmpClassChangeClassBefores)
                .HasForeignKey(d => d.ClassBeforeId)
                .HasConstraintName("FK_EmpClassChange_Class");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpClassChanges)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpClassChange_EmpData");
        });

        modelBuilder.Entity<EmpContract>(entity =>
        {
            entity.ToTable("EmpContract");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ContractId)
                .HasComment("契約代碼")
                .HasColumnName("Contract_ID");
            entity.Property(e => e.ContractType)
                .HasMaxLength(1)
                .HasComment("合約類型");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.SignDate)
                .HasComment("簽約日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Contract).WithMany(p => p.EmpContracts)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpContract_Contract");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpContractCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpContract_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpContracts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpContract_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpContractUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpContract_User1");
        });

        modelBuilder.Entity<EmpCostCenter>(entity =>
        {
            entity.ToTable("EmpCostCenter");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CostCenterStdId)
                .HasComment("成本中心")
                .HasColumnName("CostCenterStd_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Proportion).HasComment("比例%");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("備註");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.CostCenterStd).WithMany(p => p.EmpCostCenters)
                .HasForeignKey(d => d.CostCenterStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpCostCenter_CostCenterStd");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpCostCenters)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpCostCenter_EmpData");
        });

        modelBuilder.Entity<EmpDataPersonal>(entity =>
        {
            entity.HasKey(e => e.EmpDataId);

            entity.ToTable("EmpDataPersonal");

            entity.Property(e => e.EmpDataId)
                .ValueGeneratedNever()
                .HasComment("員工識別碼");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasComment("地址");
            entity.Property(e => e.Blood)
                .HasMaxLength(50)
                .HasComment("血型");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmergencyAddress)
                .HasMaxLength(500)
                .HasComment("緊急聯絡人地址");
            entity.Property(e => e.EmergencyName)
                .HasMaxLength(100)
                .HasComment("緊急聯絡人");
            entity.Property(e => e.EmergencyPhone)
                .HasMaxLength(100)
                .HasComment("緊急聯絡人電話");
            entity.Property(e => e.EmergencyRelation)
                .HasMaxLength(100)
                .HasComment("緊急聯絡人關係");
            entity.Property(e => e.IntroducerId).HasComment("介紹人識別碼");
            entity.Property(e => e.IntroducerName)
                .HasMaxLength(100)
                .HasComment("介紹人姓名");
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .HasComment("手機");
            entity.Property(e => e.PassportName)
                .HasMaxLength(100)
                .HasComment("護照姓名");
            entity.Property(e => e.PassportNumber)
                .HasMaxLength(50)
                .HasComment("護照號碼");
            entity.Property(e => e.PersonalEmail)
                .HasMaxLength(100)
                .HasComment("個人Email");
            entity.Property(e => e.RegisterAddress)
                .HasMaxLength(500)
                .HasComment("戶籍地址");
            entity.Property(e => e.RegisterTel)
                .HasMaxLength(50)
                .HasComment("戶籍電話");
            entity.Property(e => e.Tel)
                .HasMaxLength(50)
                .HasComment("電話");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpDataPersonal)
                .HasForeignKey<EmpDataPersonal>(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataPersonal_EmpData");
        });

        modelBuilder.Entity<EmpDataPhoto>(entity =>
        {
            entity.HasKey(e => e.EmpDataId);

            entity.ToTable("EmpDataPhoto");

            entity.Property(e => e.EmpDataId)
                .ValueGeneratedNever()
                .HasComment("員工識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.PhotoId).HasComment("Guid");
            entity.Property(e => e.PhotoImage).HasComment("圖片");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpDataPhoto)
                .HasForeignKey<EmpDataPhoto>(d => d.EmpDataId)
                .HasConstraintName("FK_EmpDataPhoto_EmpData");
        });

        modelBuilder.Entity<EmpDataPhotoTemp>(entity =>
        {
            entity.ToTable("EmpDataPhotoTemp");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Guid");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.PhotoImage).HasComment("圖片");
        });

        modelBuilder.Entity<EmpDataWork>(entity =>
        {
            entity.ToTable("EmpDataWork");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址");
            entity.Property(e => e.AssumeDate)
                .HasComment("到職日")
                .HasColumnType("datetime");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.Blood)
                .HasMaxLength(2)
                .HasComment("血型");
            entity.Property(e => e.BringNumber).HasComment("撫養人數");
            entity.Property(e => e.ChangeFunction).HasMaxLength(50);
            entity.Property(e => e.CompanyEmail)
                .HasMaxLength(60)
                .HasComment("公司Email");
            entity.Property(e => e.CompanyId)
                .HasComment("公司代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.EmergencyAddress)
                .HasMaxLength(150)
                .HasComment("緊急連絡人地址");
            entity.Property(e => e.EmergencyName)
                .HasMaxLength(50)
                .HasComment("緊急聯絡人");
            entity.Property(e => e.EmergencyPhone)
                .HasMaxLength(25)
                .HasComment("緊急聯絡人電話");
            entity.Property(e => e.EmergencyRelation)
                .HasMaxLength(50)
                .HasComment("緊急連絡人關係");
            entity.Property(e => e.EmpChangeId).HasColumnName("EmpChange_ID");
            entity.Property(e => e.EmpChangeType).HasMaxLength(15);
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .HasComment("員工編號")
                .HasColumnName("EmpID");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasComment("姓名");
            entity.Property(e => e.EmpNameEn)
                .HasMaxLength(50)
                .HasComment("英文名")
                .HasColumnName("EmpNameEN");
            entity.Property(e => e.EmpPicPath).HasComment("員工圖檔路徑");
            entity.Property(e => e.EmpTypeId)
                .HasComment("員工別代碼")
                .HasColumnName("EmpType_ID");
            entity.Property(e => e.EndSalary).HasComment("End Salary");
            entity.Property(e => e.ExcuteDate).HasColumnType("datetime");
            entity.Property(e => e.F183).HasComment("居留滿183天");
            entity.Property(e => e.ForeignType)
                .HasMaxLength(1)
                .HasComment("外藉身分註記   本人：Y  外籍配偶(含港澳配偶)：1 大陸配偶：2");
            entity.Property(e => e.GradeId)
                .HasComment("職等代碼")
                .HasColumnName("Grade_ID");
            entity.Property(e => e.Health)
                .HasMaxLength(1)
                .HasComment("健康狀況");
            entity.Property(e => e.HireId)
                .HasComment("雇用別代碼")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.HistoryDate)
                .HasComment("年資起算日")
                .HasColumnType("datetime");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號(居留證號)")
                .HasColumnName("IDNumber");
            entity.Property(e => e.Introducer).HasMaxLength(50);
            entity.Property(e => e.IntroducerId)
                .HasComment("介紹人代碼")
                .HasColumnName("IntroducerID");
            entity.Property(e => e.JobFunctionId)
                .HasComment("職務代碼")
                .HasColumnName("JobFunction_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.LeaveDate)
                .HasComment("離職日")
                .HasColumnType("datetime");
            entity.Property(e => e.Married).HasComment("婚姻狀況(true:已婚)");
            entity.Property(e => e.Match).HasComment("職缺媒合");
            entity.Property(e => e.MilitaryId)
                .HasComment("服役別代碼")
                .HasColumnName("Military_ID");
            entity.Property(e => e.Mobile)
                .HasMaxLength(20)
                .HasComment("手機");
            entity.Property(e => e.MoeaempType)
                .HasMaxLength(2)
                .HasComment("經濟部快報職工類別")
                .HasColumnName("MOEAEmpType");
            entity.Property(e => e.MoeahireType)
                .HasMaxLength(1)
                .HasComment("經濟部快報受雇分類")
                .HasColumnName("MOEAHireType");
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.NationType).HasComment("本國人true");
            entity.Property(e => e.NeverHireFlag).HasComment("永不錄用註記");
            entity.Property(e => e.OutJobTitleId)
                .HasComment("外派職稱")
                .HasColumnName("OutJobTitle_ID");
            entity.Property(e => e.PassportName)
                .HasMaxLength(100)
                .HasComment("護照姓名");
            entity.Property(e => e.PersonalEmail)
                .HasMaxLength(60)
                .HasComment("個人Email");
            entity.Property(e => e.PositionId)
                .HasComment("職級代碼")
                .HasColumnName("Position_ID");
            entity.Property(e => e.PostId)
                .HasMaxLength(12)
                .HasComment("護照號碼")
                .HasColumnName("PostID");
            entity.Property(e => e.RegisterAddress)
                .HasMaxLength(150)
                .HasComment("戶籍地址");
            entity.Property(e => e.RegisterTel)
                .HasMaxLength(20)
                .HasComment("戶籍電話");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.SalaryReportDeptId)
                .HasComment("薪資報表歸屬單位")
                .HasColumnName("SalaryReportDept_ID");
            entity.Property(e => e.SalaryRoleId)
                .HasComment("薪資角色ID")
                .HasColumnName("SalaryRole_ID");
            entity.Property(e => e.Sex)
                .HasMaxLength(1)
                .HasComment("性別");
            entity.Property(e => e.SpecialIdentity)
                .HasMaxLength(50)
                .HasComment("特殊身分註記");
            entity.Property(e => e.TaxId)
                .HasMaxLength(12)
                .HasComment("稅籍編碼")
                .HasColumnName("TaxID");
            entity.Property(e => e.Tel)
                .HasMaxLength(20)
                .HasComment("電話");
            entity.Property(e => e.TrailDate)
                .HasComment("試用期滿日")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId).HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkLocationId)
                .HasComment("工作地點代碼")
                .HasColumnName("WorkLocation_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_Company");

            entity.HasOne(d => d.Cost).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_Cost");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpDataWorkCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_EmpDataWork_User");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpDataWorkDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_Dept");

            entity.HasOne(d => d.EmpChange).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.EmpChangeId)
                .HasConstraintName("FK_EmpDataWork_EmpChange");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_EmpData");

            entity.HasOne(d => d.EmpType).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_EmpDataWork_EmpType");

            entity.HasOne(d => d.Grade).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_EmpDataWork_Grade");

            entity.HasOne(d => d.Hire).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.HireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_Hire");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_EmpDataWork_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpDataWorkJobTitles)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_EmpDataWork_JobTitle");

            entity.HasOne(d => d.Military).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.MilitaryId)
                .HasConstraintName("FK_EmpDataWork_Military");

            entity.HasOne(d => d.Nation).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDataWork_Nation");

            entity.HasOne(d => d.OutJobTitle).WithMany(p => p.EmpDataWorkOutJobTitles)
                .HasForeignKey(d => d.OutJobTitleId)
                .HasConstraintName("FK_EmpDataWork_JobTitle1");

            entity.HasOne(d => d.Position).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_EmpDataWork_Position");

            entity.HasOne(d => d.SalaryReportDept).WithMany(p => p.EmpDataWorkSalaryReportDepts)
                .HasForeignKey(d => d.SalaryReportDeptId)
                .HasConstraintName("FK_EmpDataWork_Dept1");

            entity.HasOne(d => d.SalaryRole).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.SalaryRoleId)
                .HasConstraintName("FK_EmpDataWork_SalaryRole");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpDataWorkUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpDataWork_User1");

            entity.HasOne(d => d.WorkLocation).WithMany(p => p.EmpDataWorks)
                .HasForeignKey(d => d.WorkLocationId)
                .HasConstraintName("FK_EmpDataWork_WorkLocation");
        });

        modelBuilder.Entity<EmpDatum>(entity =>
        {
            entity.HasIndex(e => new { e.EmpId, e.CompanyId }, "UX_EmpData").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AboriginesCode).HasComment("原住民身分(0=非原住民族/1=平地民族/2=山地民族)");
            entity.Property(e => e.AboriginesId).HasComment("原住民族別");
            entity.Property(e => e.AdAccount)
                .HasMaxLength(50)
                .HasComment("AD帳號");
            entity.Property(e => e.AssumeDate).HasComment("到職日");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.BringNumber).HasComment("撫養人數");
            entity.Property(e => e.CompanyEmail)
                .HasMaxLength(100)
                .HasComment("公司Email");
            entity.Property(e => e.CompanyId).HasComment("公司代碼");
            entity.Property(e => e.CostId).HasComment("費用別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptId).HasComment("部門代碼");
            entity.Property(e => e.DisabilityId).HasComment("身心障礙類別");
            entity.Property(e => e.DisabilityLevel).HasComment("身心障礙等級(1=極重度/2=重度/3=中度/4=輕度)");
            entity.Property(e => e.EmpFirstName)
                .HasMaxLength(50)
                .HasComment("名");
            entity.Property(e => e.EmpFirstNameEn)
                .HasMaxLength(100)
                .HasComment("英文名");
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .HasComment("員工編號");
            entity.Property(e => e.EmpLastName)
                .HasMaxLength(50)
                .HasComment("姓");
            entity.Property(e => e.EmpLastNameEn)
                .HasMaxLength(100)
                .HasComment("英文姓");
            entity.Property(e => e.EmpName)
                .HasMaxLength(100)
                .HasComment("姓名");
            entity.Property(e => e.EmpNameEn)
                .HasMaxLength(100)
                .HasComment("英文名");
            entity.Property(e => e.EmpPicPath).HasComment("員工圖檔路徑");
            entity.Property(e => e.EmpTypeId).HasComment("員工別代碼");
            entity.Property(e => e.EndSalary).HasComment("End Salary");
            entity.Property(e => e.ExtensionNumber)
                .HasMaxLength(100)
                .HasComment("公司分機號碼");
            entity.Property(e => e.F183).HasComment("居留滿183天");
            entity.Property(e => e.ForeignType)
                .HasMaxLength(1)
                .HasComment("外藉身分註記   本人：Y  外籍配偶(含港澳配偶)：1 大陸配偶：2");
            entity.Property(e => e.GovEmp).HasComment("是否為公保人員(公務人員)");
            entity.Property(e => e.GovEmpRetireDate).HasComment("公務人員屆退日期");
            entity.Property(e => e.GovEmpYear)
                .HasComment("任公職年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.GovGradeId).HasComment("官職等Id");
            entity.Property(e => e.GovInsureDate).HasComment("公保加保日期");
            entity.Property(e => e.GovRetireYear)
                .HasComment("舊制退休年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.GradeId).HasComment("職等代碼");
            entity.Property(e => e.Health)
                .HasMaxLength(1)
                .HasComment("健康狀況");
            entity.Property(e => e.HireId).HasComment("雇用別代碼");
            entity.Property(e => e.HistoryDate).HasComment("年資起算日");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(50)
                .HasComment("身分證字號(居留證號)");
            entity.Property(e => e.IsShift).HasComment("是否為輪班人員(0=否/1=是)");
            entity.Property(e => e.JobFunctionId).HasComment("職務代碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱代碼");
            entity.Property(e => e.LeaveDate).HasComment("離職日");
            entity.Property(e => e.Married).HasComment("婚姻狀況(true:已婚)");
            entity.Property(e => e.Match).HasComment("職缺媒合");
            entity.Property(e => e.MilitaryId).HasComment("服役別代碼");
            entity.Property(e => e.MoeaEmpType)
                .HasMaxLength(2)
                .HasComment("經濟部快報職工類別");
            entity.Property(e => e.MoeaHireType)
                .HasMaxLength(1)
                .HasComment("經濟部快報受雇分類");
            entity.Property(e => e.NationId).HasComment("國籍代碼");
            entity.Property(e => e.NationType).HasComment("本國人true");
            entity.Property(e => e.NeverHireFlag).HasComment("永不錄用註記");
            entity.Property(e => e.OfficialRank).HasComment("官等(委任=1/薦任=2/簡任=3)");
            entity.Property(e => e.OutJobTitleId).HasComment("外派職稱");
            entity.Property(e => e.PositionId).HasComment("職級代碼");
            entity.Property(e => e.PresentDate).HasComment("最後現職日期");
            entity.Property(e => e.PrintSort).HasComment("列印順序");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.RetireDate).HasComment("屆退日期");
            entity.Property(e => e.SalaryReportDeptId).HasComment("薪資報表歸屬單位");
            entity.Property(e => e.SalaryRoleId).HasComment("薪資角色ID");
            entity.Property(e => e.Sex)
                .HasMaxLength(1)
                .HasComment("性別");
            entity.Property(e => e.SpecialIdentity)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))")
                .HasComment("特殊身分註記");
            entity.Property(e => e.TaxId)
                .HasMaxLength(50)
                .HasComment("稅籍編碼");
            entity.Property(e => e.TrailDate).HasComment("試用期滿日");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.WorkLocationId).HasComment("工作地點代碼");

            entity.HasOne(d => d.Aborigines).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.AboriginesId)
                .HasConstraintName("FK_EmpData_Aborigines");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpData_Company");

            entity.HasOne(d => d.Cost).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpData_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpDatumDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpData_Dept");

            entity.HasOne(d => d.Disability).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.DisabilityId)
                .HasConstraintName("FK_EmpData_Disability");

            entity.HasOne(d => d.EmpType).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_EmpData_EmpType");

            entity.HasOne(d => d.GovGrade).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.GovGradeId)
                .HasConstraintName("FK_EmpData_GovGrade");

            entity.HasOne(d => d.Grade).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_EmpData_Grade");

            entity.HasOne(d => d.Hire).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.HireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpData_Hire");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_EmpData_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpDatumJobTitles)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_EmpData_JobTitle");

            entity.HasOne(d => d.Military).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.MilitaryId)
                .HasConstraintName("FK_EmpData_Military");

            entity.HasOne(d => d.Nation).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpData_Nation");

            entity.HasOne(d => d.OutJobTitle).WithMany(p => p.EmpDatumOutJobTitles)
                .HasForeignKey(d => d.OutJobTitleId)
                .HasConstraintName("FK_EmpData_JobTitle1");

            entity.HasOne(d => d.Position).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_EmpData_Position");

            entity.HasOne(d => d.SalaryReportDept).WithMany(p => p.EmpDatumSalaryReportDepts)
                .HasForeignKey(d => d.SalaryReportDeptId)
                .HasConstraintName("FK_EmpData_SalaryReportDept");

            entity.HasOne(d => d.SalaryRole).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.SalaryRoleId)
                .HasConstraintName("FK_EmpData_SalaryRole");

            entity.HasOne(d => d.WorkLocation).WithMany(p => p.EmpData)
                .HasForeignKey(d => d.WorkLocationId)
                .HasConstraintName("FK_EmpData_WorkLocation");

            entity.HasMany(d => d.Skills).WithMany(p => p.EmpData)
                .UsingEntity<Dictionary<string, object>>(
                    "EmpSkill",
                    r => r.HasOne<Skill>().WithMany()
                        .HasForeignKey("SkillId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmpSkill_Skill"),
                    l => l.HasOne<EmpDatum>().WithMany()
                        .HasForeignKey("EmpDataId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmpSkill_EmpData"),
                    j =>
                    {
                        j.HasKey("EmpDataId", "SkillId");
                        j.ToTable("EmpSkill");
                        j.IndexerProperty<int>("EmpDataId").HasComment("員工代碼");
                        j.IndexerProperty<int>("SkillId").HasComment("專業技能代碼");
                    });
        });

        modelBuilder.Entity<EmpDoor>(entity =>
        {
            entity.ToTable("EmpDoor");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.CardNo)
                .HasMaxLength(20)
                .HasComment("卡號");
            entity.Property(e => e.CardType)
                .HasMaxLength(1)
                .HasComment("卡別");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Memo1)
                .HasMaxLength(40)
                .HasComment("備註一");
            entity.Property(e => e.Memo2)
                .HasMaxLength(40)
                .HasComment("備註二");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpDoors)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDoor_EmpData");
        });

        modelBuilder.Entity<EmpDutyCard>(entity =>
        {
            entity.ToTable("EmpDutyCard");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Awl)
                .HasComment("曠職轉假單")
                .HasColumnName("AWL");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CardNo)
                .HasMaxLength(12)
                .HasComment("卡號");
            entity.Property(e => e.CardTypeNo)
                .HasMaxLength(10)
                .HasComment("卡片編號");
            entity.Property(e => e.CompareFlag).HasComment("是否比對");
            entity.Property(e => e.DebitAmount).HasComment("扣款金額");
            entity.Property(e => e.DutyMonth).HasComment("月工時");
            entity.Property(e => e.DutyMonthId)
                .HasComment("月工時代碼")
                .HasColumnName("DutyMonth_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.FormalCard).HasComment("是否為正式卡");
            entity.Property(e => e.Otot)
                .HasComment("加班超時轉加班單")
                .HasColumnName("OTOT");

            entity.HasOne(d => d.DutyMonthNavigation).WithMany(p => p.EmpDutyCards)
                .HasForeignKey(d => d.DutyMonthId)
                .HasConstraintName("FK_EmpDutyCard_DutyMonth");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpDutyCards)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpDutyCard_EmpData");
        });

        modelBuilder.Entity<EmpEducation>(entity =>
        {
            entity.ToTable("EmpEducation");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginYearMonth)
                .HasMaxLength(7)
                .HasComment("起始年月");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.Degree).HasComment("取得學位");
            entity.Property(e => e.DeptDescription)
                .HasMaxLength(100)
                .HasComment("科系名稱");
            entity.Property(e => e.EducationId).HasComment("教育程度代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.EndYearMonth)
                .HasMaxLength(7)
                .HasComment("結束年月");
            entity.Property(e => e.SchoolDeptId).HasComment("科系名稱");
            entity.Property(e => e.SchoolName)
                .HasMaxLength(100)
                .HasComment("學校名稱");
            entity.Property(e => e.TopEducation).HasComment("最高學歷");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Education).WithMany(p => p.EmpEducations)
                .HasForeignKey(d => d.EducationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEducation_Education");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpEducations)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEducation_EmpData");

            entity.HasOne(d => d.SchoolDept).WithMany(p => p.EmpEducations)
                .HasForeignKey(d => d.SchoolDeptId)
                .HasConstraintName("FK_EmpEducation_SchoolDept");
        });

        modelBuilder.Entity<EmpEnforce>(entity =>
        {
            entity.ToTable("EmpEnforce");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Account)
                .HasMaxLength(20)
                .HasComment("帳號");
            entity.Property(e => e.AccountName)
                .HasMaxLength(30)
                .HasComment("帳戶");
            entity.Property(e => e.AmountPaid).HasComment("累計已還金額");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .HasComment("匯款銀行");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Creditor)
                .HasMaxLength(70)
                .HasComment("債權人");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EnforceType)
                .HasMaxLength(1)
                .HasComment("扣款類別(1.國稅局,2.法院) ");
            entity.Property(e => e.Fee).HasComment("手續費");
            entity.Property(e => e.OfficialDocDate)
                .HasComment("發函日期")
                .HasColumnType("datetime");
            entity.Property(e => e.OfficialDocNo)
                .HasMaxLength(60)
                .HasComment("發函文號");
            entity.Property(e => e.OfficialSector)
                .HasMaxLength(30)
                .HasComment("發函單位");
            entity.Property(e => e.RepaymentRate).HasComment("還款比例");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態");
            entity.Property(e => e.TotalAmount).HasComment("總金額");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpEnforces)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforce_EmpData");
        });

        modelBuilder.Entity<EmpEnforceDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClearSalary).HasComment("發薪淨額");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EnforceRate).HasComment("薪資扣款比率");
            entity.Property(e => e.EnforceValue).HasComment("強制扣款金額");
            entity.Property(e => e.Fee).HasComment("手續費");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.MaxLimitAmount).HasComment("最大總額設定");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpEnforceData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforceData_EmpData");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.EmpEnforceData)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforceData_SalaryItem");
        });

        modelBuilder.Entity<EmpEnforceDetail>(entity =>
        {
            entity.ToTable("EmpEnforceDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpEnforceDataId)
                .HasComment("強制每月扣款代碼")
                .HasColumnName("EmpEnforceData_ID");
            entity.Property(e => e.EmpEnforceId)
                .HasComment("員工強制扣款項目代碼")
                .HasColumnName("EmpEnforce_ID");
            entity.Property(e => e.EnforceValue).HasComment("強制扣款金額");
            entity.Property(e => e.Fee).HasComment("手續費");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpEnforceDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforceDetail_EmpData");

            entity.HasOne(d => d.EmpEnforceData).WithMany(p => p.EmpEnforceDetails)
                .HasForeignKey(d => d.EmpEnforceDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforceDetail_EmpEnforceData");

            entity.HasOne(d => d.EmpEnforce).WithMany(p => p.EmpEnforceDetails)
                .HasForeignKey(d => d.EmpEnforceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforceDetail_EmpEnforce");
        });

        modelBuilder.Entity<EmpEnforcelimit>(entity =>
        {
            entity.ToTable("EmpEnforcelimit");

            entity.HasIndex(e => e.EmpDataId, "IX_EmpEnforcelimit").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.MaxLimitAmount).HasComment("最大總額設定");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpEnforcelimitCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforcelimit_User");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpEnforcelimit)
                .HasForeignKey<EmpEnforcelimit>(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpEnforcelimit_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpEnforcelimitUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpEnforcelimit_User1");
        });

        modelBuilder.Entity<EmpGeneralHoliday>(entity =>
        {
            entity.ToTable("EmpGeneralHoliday");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.Year).HasMaxLength(4);

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpGeneralHolidays)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpGeneralHoliday_EmpData");
        });

        modelBuilder.Entity<EmpGroup>(entity =>
        {
            entity.ToTable("EmpGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.GroupInsureId)
                .HasComment("團保參數代碼")
                .HasColumnName("GroupInsure_ID");
            entity.Property(e => e.InsureBirthDay)
                .HasComment("投保人生日")
                .HasColumnType("datetime");
            entity.Property(e => e.InsureIdnumber)
                .HasMaxLength(12)
                .HasComment("投保人身份證字號")
                .HasColumnName("InsureIDNumber");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.InsureName)
                .HasMaxLength(30)
                .HasComment("投保人姓名");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasComment("註記");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .HasComment("狀態");
            entity.Property(e => e.Unpay).HasComment("上月未扣");
            entity.Property(e => e.WorkWay)
                .HasMaxLength(20)
                .HasComment("經辦工作");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpGroups)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpGroup_EmpData");

            entity.HasOne(d => d.GroupInsure).WithMany(p => p.EmpGroups)
                .HasForeignKey(d => d.GroupInsureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpGroup_GroupInsure");
        });

        modelBuilder.Entity<EmpGuarantee>(entity =>
        {
            entity.ToTable("EmpGuarantee");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("保證人地址");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Birthday)
                .HasComment("保證人生日")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EnsureDate)
                .HasComment("對保日期")
                .HasColumnType("datetime");
            entity.Property(e => e.GuaranteeName)
                .HasMaxLength(10)
                .HasComment("保證人姓名");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("保證人身份證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.Mobile)
                .HasMaxLength(20)
                .HasComment("保證人手機");
            entity.Property(e => e.Remark).HasMaxLength(100);
            entity.Property(e => e.Tel)
                .HasMaxLength(20)
                .HasComment("保證人電話");
            entity.Property(e => e.Type).HasMaxLength(1);

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpGuarantees)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpGuarantee_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpGuarantees)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpGuarantee_EmpData");
        });

        modelBuilder.Entity<EmpHealth>(entity =>
        {
            entity.ToTable("EmpHealth");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckFlag)
                .HasMaxLength(1)
                .HasComment("檢查註記");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InsureConditionId)
                .HasComment("投保條件代碼")
                .HasColumnName("InsureCondition_ID");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.OrgPersonalMoney).HasComment("原個人負擔");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.Status)
                .HasMaxLength(4)
                .HasComment("狀態");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpHealthCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealth_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHealths)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealth_EmpData");

            entity.HasOne(d => d.InsureCondition).WithMany(p => p.EmpHealths)
                .HasForeignKey(d => d.InsureConditionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealth_InsureCondition");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpHealthUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpHealth_User1");
        });

        modelBuilder.Entity<EmpHealthAdd>(entity =>
        {
            entity.ToTable("EmpHealthAdd");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.Multiple).HasComment("減免投保金額倍數");
            entity.Property(e => e.PayDate)
                .HasComment("給付日期")
                .HasColumnType("datetime");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.PersonalRate).HasComment("個人提撥率");
            entity.Property(e => e.PersonalSalary).HasComment("個人薪資");
            entity.Property(e => e.Salary).HasComment("薪資");
            entity.Property(e => e.TotalSalary).HasComment("薪資總額");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpHealthAdds)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthAdd_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHealthAdds)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthAdd_EmpData");
        });

        modelBuilder.Entity<EmpHealthMember>(entity =>
        {
            entity.ToTable("EmpHealthMember");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InsureBirthDay)
                .HasComment("投保人生日")
                .HasColumnType("datetime");
            entity.Property(e => e.InsureConditionId)
                .HasComment("投保條件代碼")
                .HasColumnName("InsureCondition_ID");
            entity.Property(e => e.InsureIdnumber)
                .HasMaxLength(12)
                .HasComment("投保人身份證字號")
                .HasColumnName("InsureIDNumber");
            entity.Property(e => e.InsureName)
                .HasMaxLength(30)
                .HasComment("投保人姓名");
            entity.Property(e => e.NationType).HasComment("本國籍:true/外國籍:false");
            entity.Property(e => e.RelativesId)
                .HasComment("稱謂主檔代碼")
                .HasColumnName("Relatives_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHealthMembers)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthMember_EmpData");

            entity.HasOne(d => d.InsureCondition).WithMany(p => p.EmpHealthMembers)
                .HasForeignKey(d => d.InsureConditionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthMember_InsureCondition");

            entity.HasOne(d => d.Relatives).WithMany(p => p.EmpHealthMembers)
                .HasForeignKey(d => d.RelativesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthMember_Relatives");
        });

        modelBuilder.Entity<EmpHealthParttime>(entity =>
        {
            entity.ToTable("EmpHealthParttime");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClearSalary).HasComment("發薪淨額");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年份");
            entity.Property(e => e.PayDate)
                .HasComment("付款日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Salary).HasComment("補充保費");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHealthParttimes)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthParttime_EmpData");
        });

        modelBuilder.Entity<EmpHealthYear>(entity =>
        {
            entity.ToTable("EmpHealthYear");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpHealthMemberId)
                .HasComment("員工眷屬代碼")
                .HasColumnName("EmpHealthMember_ID");
            entity.Property(e => e.HealthYear)
                .HasMaxLength(4)
                .HasComment("健保年度");
            entity.Property(e => e.SalaryApr).HasComment("四月金額");
            entity.Property(e => e.SalaryAug).HasComment("八月金額");
            entity.Property(e => e.SalaryDec).HasComment("十二月金額");
            entity.Property(e => e.SalaryFeb).HasComment("二月金額");
            entity.Property(e => e.SalaryJan).HasComment("一月金額");
            entity.Property(e => e.SalaryJul).HasComment("七月金額");
            entity.Property(e => e.SalaryJun).HasComment("六月金額");
            entity.Property(e => e.SalaryMar).HasComment("三月金額");
            entity.Property(e => e.SalaryMay).HasComment("五月金額");
            entity.Property(e => e.SalaryNov).HasComment("十一月金額");
            entity.Property(e => e.SalaryOct).HasComment("十月金額");
            entity.Property(e => e.SalarySep).HasComment("九月金額");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHealthYears)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHealthYear_EmpData");

            entity.HasOne(d => d.EmpHealthMember).WithMany(p => p.EmpHealthYears)
                .HasForeignKey(d => d.EmpHealthMemberId)
                .HasConstraintName("FK_EmpHealthYear_EmpHealthMember");
        });

        modelBuilder.Entity<EmpHoliday>(entity =>
        {
            entity.ToTable("EmpHoliday");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CanUseCount).HasComment("可用數");
            entity.Property(e => e.Deferred).HasComment("遞延數");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ExtendAbsentId)
                .HasComment("遞延前假別")
                .HasColumnName("ExtendAbsent_ID");
            entity.Property(e => e.OrgEndDate)
                .HasComment("遞延前迄日")
                .HasColumnType("datetime");
            entity.Property(e => e.OtId)
                .HasComment("加班單ID")
                .HasColumnName("OT_ID");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("資料類別");
            entity.Property(e => e.UsedCount).HasComment("已用數");
            entity.Property(e => e.UserCreate).HasDefaultValueSql("((0))");
            entity.Property(e => e.WorkAdjId)
                .HasComment("追補加班單ID")
                .HasColumnName("WorkAdj_ID");

            entity.HasOne(d => d.Absent).WithMany(p => p.EmpHolidays)
                .HasForeignKey(d => d.AbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHoliday_Absent");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpHolidays)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpHoliday_EmpData");

            entity.HasOne(d => d.Ot).WithMany(p => p.EmpHolidays)
                .HasForeignKey(d => d.OtId)
                .HasConstraintName("FK_EmpHoliday_EmpOvertime");

            entity.HasOne(d => d.WorkAdj).WithMany(p => p.EmpHolidays)
                .HasForeignKey(d => d.WorkAdjId)
                .HasConstraintName("FK_EmpHoliday_EmpWorkAdjust");
        });

        modelBuilder.Entity<EmpIdlist>(entity =>
        {
            entity.ToTable("EmpIDList");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .HasComment("員工編號")
                .HasColumnName("EmpID");
            entity.Property(e => e.UsedDate)
                .HasComment("取用日")
                .HasColumnType("datetime");
            entity.Property(e => e.UsedType)
                .HasMaxLength(1)
                .HasComment("是否使用");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpIdlists)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpIDList_Company");
        });

        modelBuilder.Entity<EmpInsureCostAdjust>(entity =>
        {
            entity.ToTable("EmpInsureCostAdjust");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AdjustAmount).HasComment("調整金額");
            entity.Property(e => e.AdjustMonth)
                .HasMaxLength(7)
                .HasComment("追捕年月");
            entity.Property(e => e.AdjustType)
                .HasMaxLength(1)
                .HasComment("調整類別(P:個人/C:公司)");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpHealthMemberId)
                .HasComment("員工眷保代碼")
                .HasColumnName("EmpHealthMember_ID");
            entity.Property(e => e.InsureType)
                .HasMaxLength(1)
                .HasComment("保險別(L:勞保/H:健保/R:勞退)");
            entity.Property(e => e.Operator)
                .HasMaxLength(1)
                .HasComment("加減項(+/-)");
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .HasComment("原因");
            entity.Property(e => e.SalaryDate)
                .HasComment("追捕計薪日")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("投保者(1:本人/2:眷屬)");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpInsureCostAdjustCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpInsureCostAdjust_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpInsureCostAdjusts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpInsureCostAdjust_EmpData");

            entity.HasOne(d => d.EmpHealthMember).WithMany(p => p.EmpInsureCostAdjusts)
                .HasForeignKey(d => d.EmpHealthMemberId)
                .HasConstraintName("FK_EmpInsureCostAdjust_EmpHealthMember");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpInsureCostAdjustUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpInsureCostAdjust_User1");
        });

        modelBuilder.Entity<EmpJobAssume>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EmpJobAssumeData");

            entity.ToTable("EmpJobAssume");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.JobAssumeDate)
                .HasComment("任本職日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpJobAssumeCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpJobAssumeData_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpJobAssumes)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpJobAssumeData_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpJobAssumeUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpJobAssumeData_User1");
        });

        modelBuilder.Entity<EmpJobExp>(entity =>
        {
            entity.ToTable("EmpJobExp");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("本職日期(起)");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptId).HasComment("單位識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工編號識別碼");
            entity.Property(e => e.EndDate).HasComment("本職日期(迄)");
            entity.Property(e => e.JobDutie).HasComment("工作職掌");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpJobExps)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpJobExp_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpJobExps)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpJobExp_EmpData");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpJobExps)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpJobExp_JobTitle");
        });

        modelBuilder.Entity<EmpLabor>(entity =>
        {
            entity.ToTable("EmpLabor");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckFlag)
                .HasMaxLength(1)
                .HasComment("檢查註記");
            entity.Property(e => e.CompanyGeneral).HasComment("普通事故保險費公司負擔");
            entity.Property(e => e.CompanyHurt).HasComment("職業災害保險費公司負擔");
            entity.Property(e => e.CompanyJob).HasComment("就業保險費公司負擔");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.HurtMoney).HasComment("職保月投保薪資");
            entity.Property(e => e.InsureConditionId)
                .HasComment("投保條件代碼")
                .HasColumnName("InsureCondition_ID");
            entity.Property(e => e.InsureMoney).HasComment("勞就保月投保薪資");
            entity.Property(e => e.PersonalGeneral).HasComment("普通事故保險費個人負擔");
            entity.Property(e => e.PersonalHurt).HasComment("職業災害保險費個人負擔");
            entity.Property(e => e.PersonalJob).HasComment("就業保險費個人負擔");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.Status)
                .HasMaxLength(7)
                .HasComment("狀態");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpLaborCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLabor_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpLabors)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLabor_EmpData");

            entity.HasOne(d => d.InsureCondition).WithMany(p => p.EmpLabors)
                .HasForeignKey(d => d.InsureConditionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLabor_InsureCondition");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpLaborUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpLabor_User1");
        });

        modelBuilder.Entity<EmpLang>(entity =>
        {
            entity.ToTable("EmpLang");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.LangId)
                .HasComment("語文能力代碼")
                .HasColumnName("Lang_ID");
            entity.Property(e => e.Listening)
                .HasMaxLength(1)
                .HasComment("聽");
            entity.Property(e => e.Reading)
                .HasMaxLength(1)
                .HasComment("讀");
            entity.Property(e => e.Speaking)
                .HasMaxLength(1)
                .HasComment("說");
            entity.Property(e => e.Writing)
                .HasMaxLength(1)
                .HasComment("寫");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpLangs)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_EmpLang_EmpData");

            entity.HasOne(d => d.Lang).WithMany(p => p.EmpLangs)
                .HasForeignKey(d => d.LangId)
                .HasConstraintName("FK_EmpLang_Lang");
        });

        modelBuilder.Entity<EmpLangCertificate>(entity =>
        {
            entity.ToTable("EmpLangCertificate");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CertificateNo)
                .HasMaxLength(100)
                .HasComment("證照號碼");
            entity.Property(e => e.CertificateUnit)
                .HasMaxLength(100)
                .HasComment("發照單位");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.LangCertificateId).HasComment("語言證照識別碼");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpLangCertificates)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLangCertificate_EmpData");

            entity.HasOne(d => d.LangCertificate).WithMany(p => p.EmpLangCertificates)
                .HasForeignKey(d => d.LangCertificateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLangCertificate_LangCertificate");
        });

        modelBuilder.Entity<EmpLayoff>(entity =>
        {
            entity.ToTable("EmpLayoff");

            entity.HasIndex(e => e.EmpDataId, "UX_EmpLayoff_EmpData").IsUnique();

            entity.HasIndex(e => new { e.CompanyId, e.FormNo }, "UX_EmpLayoff_FormNo").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.ApplyDate).HasComment("申請日期");
            entity.Property(e => e.AverageSalary).HasComment("平均工資");
            entity.Property(e => e.CalculateTotal).HasComment("試算總計");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.FormNo)
                .HasMaxLength(50)
                .HasComment("表單編號");
            entity.Property(e => e.FormNoEss)
                .HasMaxLength(50)
                .HasComment("ESS申請單號");
            entity.Property(e => e.HistoryDate).HasComment("年資起算日");
            entity.Property(e => e.HistoryDay).HasComment("工作年資(日)");
            entity.Property(e => e.HistoryMonth).HasComment("工作年資(月)");
            entity.Property(e => e.HistoryYear).HasComment("工作年資(年)");
            entity.Property(e => e.IsPayment).HasComment("付款狀態(0=未付款/1=已付款)");
            entity.Property(e => e.LayoffAmount).HasComment("資遣費");
            entity.Property(e => e.LayoffDate).HasComment("勞動契約終止日");
            entity.Property(e => e.LayoffExpression)
                .HasMaxLength(500)
                .HasComment("資遣費計算");
            entity.Property(e => e.LayoffReason)
                .HasMaxLength(100)
                .HasComment("資遣原因");
            entity.Property(e => e.Memo).HasComment("備註");
            entity.Property(e => e.OverDay).HasComment("預告期間天數");
            entity.Property(e => e.PaymentDate).HasComment("付款日期");
            entity.Property(e => e.PresetLayoffDate).HasComment("勞動契約預設終止日");
            entity.Property(e => e.PreviewAmount).HasComment("預告工資");
            entity.Property(e => e.PreviewDate).HasComment("預告起算日期");
            entity.Property(e => e.PreviewDay).HasComment("法定提前預告天數");
            entity.Property(e => e.PreviewExpression)
                .HasMaxLength(500)
                .HasComment("預告工資計算");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態(n=新制/o=舊制)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.VoucherNo)
                .HasMaxLength(50)
                .HasComment("傳票號碼");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpLayoff)
                .HasForeignKey<EmpLayoff>(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLayoff_EmpData");
        });

        modelBuilder.Entity<EmpLicense>(entity =>
        {
            entity.ToTable("EmpLicense");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.EmpDataId).HasComment("員工代碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.LicenseName)
                .HasMaxLength(100)
                .HasComment("證照名稱");
            entity.Property(e => e.LicenseTypeId).HasComment("證照種類識別碼");
            entity.Property(e => e.LicensenNo)
                .HasMaxLength(100)
                .HasComment("證照號碼");
            entity.Property(e => e.LicensingUnit)
                .HasMaxLength(100)
                .HasComment("發照單位");
            entity.Property(e => e.Memo).HasComment("備註");
            entity.Property(e => e.Year).HasComment("年度");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpLicenses)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpLicense_EmpData");

            entity.HasOne(d => d.LicenseType).WithMany(p => p.EmpLicenses)
                .HasForeignKey(d => d.LicenseTypeId)
                .HasConstraintName("FK_EmpLicense_LicenseType");
        });

        modelBuilder.Entity<EmpMember>(entity =>
        {
            entity.ToTable("EmpMember");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.Cohabit).HasComment("是否同住");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.Deceased).HasComment("已故true");
            entity.Property(e => e.EmpDataId).HasComment("員工代碼");
            entity.Property(e => e.Insurance).HasComment("是否參加眷保");
            entity.Property(e => e.MemberBirthday)
                .HasComment("成員生日")
                .HasColumnType("datetime");
            entity.Property(e => e.MemberIdnumber)
                .HasMaxLength(12)
                .HasComment("成員身份證字號")
                .HasColumnName("MemberIDNumber");
            entity.Property(e => e.MemberName)
                .HasMaxLength(15)
                .HasComment("成員姓名");
            entity.Property(e => e.MemberNameEn)
                .HasMaxLength(50)
                .HasComment("成員英文姓名");
            entity.Property(e => e.PassportBeginDate)
                .HasComment("護照起始日")
                .HasColumnType("datetime");
            entity.Property(e => e.PassportEndDate)
                .HasComment("護照結束日")
                .HasColumnType("datetime");
            entity.Property(e => e.PassportNo)
                .HasMaxLength(20)
                .HasComment("護照號碼");
            entity.Property(e => e.RelativesId).HasComment("稱謂代碼");
            entity.Property(e => e.ResidenceBeginDate)
                .HasComment("居留證起始日")
                .HasColumnType("datetime");
            entity.Property(e => e.ResidenceEndDate)
                .HasComment("居留證結束日")
                .HasColumnType("datetime");
            entity.Property(e => e.ResidenceNo)
                .HasMaxLength(20)
                .HasComment("居留證號");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.VisaBeginDate)
                .HasComment("簽證起始日")
                .HasColumnType("datetime");
            entity.Property(e => e.VisaEndDate)
                .HasComment("簽證到期日")
                .HasColumnType("datetime");
            entity.Property(e => e.WorkPermitBeginDate)
                .HasComment("工作證起始日")
                .HasColumnType("datetime");
            entity.Property(e => e.WorkPermitEndDate)
                .HasComment("工作證結束日")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpMembers)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpMember_EmpData");

            entity.HasOne(d => d.Relatives).WithMany(p => p.EmpMembers)
                .HasForeignKey(d => d.RelativesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpMember_Relatives");
        });

        modelBuilder.Entity<EmpMilitary>(entity =>
        {
            entity.HasKey(e => e.EmpDataId);

            entity.ToTable("EmpMilitary");

            entity.Property(e => e.EmpDataId)
                .ValueGeneratedNever()
                .HasComment("員工識別碼");
            entity.Property(e => e.MilitaryBeginDate).HasComment("服役日期(起)入營時間");
            entity.Property(e => e.MilitaryBranch).HasComment("軍種(0=陸軍/1=海軍/2=空軍)");
            entity.Property(e => e.MilitaryEndDate).HasComment("服役日期(迄)退伍生效時間");
            entity.Property(e => e.MilitaryId).HasComment("兵役別識別碼");
            entity.Property(e => e.MilitaryMemo).HasComment("兵役備註");
            entity.Property(e => e.MilitaryRank)
                .HasMaxLength(50)
                .HasComment("退伍軍階(下士、少尉、少校.....)");
            entity.Property(e => e.MilitaryYear)
                .HasComment("兵役年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.TypeOfBranch)
                .HasMaxLength(50)
                .HasComment("兵種(步兵、砲兵、裝甲兵、工兵、憲兵.....)");
            entity.Property(e => e.VolunteerMilitary).HasComment("是否為志願役(0=否/1=是)");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpMilitary)
                .HasForeignKey<EmpMilitary>(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpMilitary_EmpData");
        });

        modelBuilder.Entity<EmpMonthWork>(entity =>
        {
            entity.ToTable("EmpMonthWork");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼\r\n")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkHours).HasComment("工作時數");
            entity.Property(e => e.WorkMonth)
                .HasMaxLength(7)
                .HasComment("工作年月");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpMonthWorks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpMonthWork_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpMonthWorks)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpMonthWork_EmpData");
        });

        modelBuilder.Entity<EmpOvertime>(entity =>
        {
            entity.ToTable("EmpOvertime");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否)");
            entity.Property(e => e.AutoFlag)
                .HasMaxLength(1)
                .HasComment("自動註記");
            entity.Property(e => e.BeginTime)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckFlag).HasComment("檢查註記");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.CutTime).HasComment("用餐時間");
            entity.Property(e => e.EatFee).HasComment("誤餐費");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpScheduleDetailId)
                .HasComment("員工班表明細ID")
                .HasColumnName("EmpScheduleDetail_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.H1).HasComment("免稅加班時數");
            entity.Property(e => e.H2).HasComment("免稅加班時數");
            entity.Property(e => e.H3).HasComment("免稅加班時數");
            entity.Property(e => e.H4).HasComment("免稅加班時數");
            entity.Property(e => e.H5).HasComment("免稅加班時數");
            entity.Property(e => e.HaveDinning)
                .HasMaxLength(1)
                .HasComment("是否用餐");
            entity.Property(e => e.HourlyWage).HasComment("時薪");
            entity.Property(e => e.NtaxAmt)
                .HasComment("免稅金額")
                .HasColumnName("NTaxAmt");
            entity.Property(e => e.OffType)
                .HasMaxLength(1)
                .HasComment("休假類型");
            entity.Property(e => e.OvertimeApplication).HasComment("加班申請時數");
            entity.Property(e => e.OvertimeHours).HasComment("加班時數");
            entity.Property(e => e.OvertimeId)
                .HasComment("加班原因代碼")
                .HasColumnName("Overtime_ID");
            entity.Property(e => e.OvertimeReal).HasComment("加班實際時數");
            entity.Property(e => e.PayFlag)
                .HasMaxLength(1)
                .HasComment("已付款註記");
            entity.Property(e => e.Rate1).HasComment("各級加班費率");
            entity.Property(e => e.Rate2).HasComment("各級加班費率");
            entity.Property(e => e.Rate3).HasComment("各級加班費率");
            entity.Property(e => e.Rate4).HasComment("各級加班費率");
            entity.Property(e => e.Rate5).HasComment("各級加班費率");
            entity.Property(e => e.RelayId)
                .HasComment("備用欄位")
                .HasColumnName("Relay_ID");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.SupportDeptId)
                .HasComment("出勤部門代碼")
                .HasColumnName("SupportDept_ID");
            entity.Property(e => e.TaxAmt).HasComment("應稅金額");
            entity.Property(e => e.Th1)
                .HasComment("應稅加班時數")
                .HasColumnName("TH1");
            entity.Property(e => e.Th2)
                .HasComment("應稅加班時數")
                .HasColumnName("TH2");
            entity.Property(e => e.Th3)
                .HasComment("應稅加班時數")
                .HasColumnName("TH3");
            entity.Property(e => e.Th4)
                .HasComment("應稅加班時數")
                .HasColumnName("TH4");
            entity.Property(e => e.Th5)
                .HasComment("應稅加班時數")
                .HasColumnName("TH5");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.ToPay).HasComment("轉加班費");
            entity.Property(e => e.ToRest).HasComment("是否轉補休");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkFlag).HasComment("是否需上班");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.EmpOvertimeApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_EmpOvertime_EmpData1");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_EmpOvertime_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpOvertimeEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpOvertime_EmpData");

            entity.HasOne(d => d.EmpScheduleDetail).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.EmpScheduleDetailId)
                .HasConstraintName("FK_EmpOvertime_EmpScheduleDetail");

            entity.HasOne(d => d.Overtime).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.OvertimeId)
                .HasConstraintName("FK_EmpOvertime_Overtime");

            entity.HasOne(d => d.Relay).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.RelayId)
                .HasConstraintName("FK_EmpOvertime_EmpOvertimeRelay");

            entity.HasOne(d => d.SupportDept).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.SupportDeptId)
                .HasConstraintName("FK_EmpOvertime_Dept");

            entity.HasOne(d => d.Timetable).WithMany(p => p.EmpOvertimes)
                .HasForeignKey(d => d.TimetableId)
                .HasConstraintName("FK_EmpOvertime_Timetable");
        });

        modelBuilder.Entity<EmpOvertimeRelay>(entity =>
        {
            entity.ToTable("EmpOvertimeRelay");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplyEmpDataId)
                .HasComment("代申請人員工代碼")
                .HasColumnName("ApplyEmpData_ID");
            entity.Property(e => e.Approved)
                .HasMaxLength(1)
                .HasComment("核准(y:是/n:否)");
            entity.Property(e => e.ApprovedDate).HasColumnType("datetime");
            entity.Property(e => e.AssignedDate).HasColumnType("datetime");
            entity.Property(e => e.AutoFlag)
                .HasMaxLength(1)
                .HasComment("自動註記");
            entity.Property(e => e.BeginTime)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Cancel)
                .HasMaxLength(1)
                .HasComment("註銷狀態(1:後台刪除 2:員工銷單)");
            entity.Property(e => e.CheckFlag).HasComment("檢查註記");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.CutTime).HasComment("用餐時間");
            entity.Property(e => e.EatFee).HasComment("誤餐費");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpScheduleDetailId)
                .HasComment("員工班表明細ID")
                .HasColumnName("EmpScheduleDetail_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.H1).HasComment("免稅加班時數");
            entity.Property(e => e.H2).HasComment("免稅加班時數");
            entity.Property(e => e.H3).HasComment("免稅加班時數");
            entity.Property(e => e.H4).HasComment("免稅加班時數");
            entity.Property(e => e.H5).HasComment("免稅加班時數");
            entity.Property(e => e.HaveDinning)
                .HasMaxLength(1)
                .HasComment("是否用餐");
            entity.Property(e => e.NtaxAmt)
                .HasComment("免稅金額")
                .HasColumnName("NTaxAmt");
            entity.Property(e => e.OffType).HasMaxLength(1);
            entity.Property(e => e.OvertimeApplication).HasComment("加班申請時數");
            entity.Property(e => e.OvertimeHours).HasComment("加班時數");
            entity.Property(e => e.OvertimeId)
                .HasComment("加班原因代碼")
                .HasColumnName("Overtime_ID");
            entity.Property(e => e.OvertimeReal).HasComment("加班實際時數");
            entity.Property(e => e.PayFlag)
                .HasMaxLength(1)
                .HasComment("已付款註記");
            entity.Property(e => e.Rate1).HasComment("各級加班費率");
            entity.Property(e => e.Rate2).HasComment("各級加班費率");
            entity.Property(e => e.Rate3).HasComment("各級加班費率");
            entity.Property(e => e.Rate4).HasComment("各級加班費率");
            entity.Property(e => e.Rate5).HasComment("各級加班費率");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.SignEmpDataId).HasColumnName("SignEmpData_ID");
            entity.Property(e => e.SignStatus).HasMaxLength(1);
            entity.Property(e => e.SupportDeptId)
                .HasComment("出勤部門代碼")
                .HasColumnName("SupportDept_ID");
            entity.Property(e => e.TaxAmt).HasComment("應稅金額");
            entity.Property(e => e.Th1)
                .HasComment("應稅加班時數")
                .HasColumnName("TH1");
            entity.Property(e => e.Th2)
                .HasComment("應稅加班時數")
                .HasColumnName("TH2");
            entity.Property(e => e.Th3)
                .HasComment("應稅加班時數")
                .HasColumnName("TH3");
            entity.Property(e => e.Th4)
                .HasComment("應稅加班時數")
                .HasColumnName("TH4");
            entity.Property(e => e.Th5)
                .HasComment("應稅加班時數")
                .HasColumnName("TH5");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.ToRest).HasComment("是否轉補休");
            entity.Property(e => e.WorkFlag).HasComment("是否需上班");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.ApplyEmpData).WithMany(p => p.EmpOvertimeRelayApplyEmpData)
                .HasForeignKey(d => d.ApplyEmpDataId)
                .HasConstraintName("FK_EmpOvertimeRelay_EmpData1");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpOvertimeRelays)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_EmpOvertimeRelay_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpOvertimeRelayEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpOvertimeRelay_EmpData");

            entity.HasOne(d => d.EmpScheduleDetail).WithMany(p => p.EmpOvertimeRelays)
                .HasForeignKey(d => d.EmpScheduleDetailId)
                .HasConstraintName("FK_EmpOvertimeRelay_EmpScheduleDetail");

            entity.HasOne(d => d.Overtime).WithMany(p => p.EmpOvertimeRelays)
                .HasForeignKey(d => d.OvertimeId)
                .HasConstraintName("FK_EmpOvertimeRelay_Overtime");

            entity.HasOne(d => d.SupportDept).WithMany(p => p.EmpOvertimeRelays)
                .HasForeignKey(d => d.SupportDeptId)
                .HasConstraintName("FK_EmpOvertimeRelay_Dept");

            entity.HasOne(d => d.Timetable).WithMany(p => p.EmpOvertimeRelays)
                .HasForeignKey(d => d.TimetableId)
                .HasConstraintName("FK_EmpOvertimeRelay_Timetable");
        });

        modelBuilder.Entity<EmpPfPeriod>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("EmpPfPeriod");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Desription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("說明");
            entity.Property(e => e.PrCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("期別代碼");
            entity.Property(e => e.PrEndDate)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("期別終止日");
            entity.Property(e => e.PrName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("說明");
            entity.Property(e => e.PrStartDate)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("期別起始日");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
        });

        modelBuilder.Entity<EmpPfRecord>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Award).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.DataMonth)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("Data_Month");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EmpID");
            entity.Property(e => e.PfPeriodId).HasColumnName("PfPeriod_ID");
            entity.Property(e => e.PfScareId).HasColumnName("PfScare_ID");
            entity.Property(e => e.Rating).HasColumnType("decimal(2, 2)");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId).HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpPfRecords)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPfRecords_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpPfRecords)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPfRecords_EmpData");
        });

        modelBuilder.Entity<EmpPfScale>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("EmpPfScale");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.PfScaleDate).HasComment("考核日期");
            entity.Property(e => e.PfScaleId).HasComment("考核等級識別碼");
            entity.Property(e => e.PfScaleYear).HasComment("考核年度");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpPfScales)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPfScale_EmpData");

            entity.HasOne(d => d.PfScale).WithMany(p => p.EmpPfScales)
                .HasForeignKey(d => d.PfScaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPfScale_PfScale");
        });

        modelBuilder.Entity<EmpProject>(entity =>
        {
            entity.ToTable("EmpProject");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ProjectId)
                .HasComment("專案代碼")
                .HasColumnName("Project_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpProjects)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpProject_EmpData");

            entity.HasOne(d => d.Project).WithMany(p => p.EmpProjects)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpProject_Project");
        });

        modelBuilder.Entity<EmpProjectCost>(entity =>
        {
            entity.ToTable("EmpProjectCost");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.PayYearMonth)
                .HasMaxLength(7)
                .HasComment("計費年月");
            entity.Property(e => e.TotalNumber)
                .HasComment("總計")
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpProjectCosts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpProjectCost_EmpData");
        });

        modelBuilder.Entity<EmpProjectCostDetail>(entity =>
        {
            entity.ToTable("EmpProjectCostDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CostTarget).HasMaxLength(1);
            entity.Property(e => e.DeptId)
                .HasComment("部門ID")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.EmpProjectCostId)
                .HasComment("專案成本主檔ID")
                .HasColumnName("EmpProjectCost_ID");
            entity.Property(e => e.ProjectId)
                .HasComment("專案ID")
                .HasColumnName("Project_ID");
            entity.Property(e => e.Proportion)
                .HasComment("比例或者工時")
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("備註");
            entity.Property(e => e.Sort).HasComment("項次");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpProjectCostDetails)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_EmpProjectCostDetail_Dept");

            entity.HasOne(d => d.EmpProjectCost).WithMany(p => p.EmpProjectCostDetails)
                .HasForeignKey(d => d.EmpProjectCostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpProjectCostDetail_EmpProjectCost");

            entity.HasOne(d => d.Project).WithMany(p => p.EmpProjectCostDetails)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK_EmpProjectCostDetail_Project");
        });

        modelBuilder.Entity<EmpReporting>(entity =>
        {
            entity.ToTable("EmpReporting");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AboriginesCode).HasComment("原住民身分(0=非原住民族/1=平地民族/2=山地民族)");
            entity.Property(e => e.AboriginesId).HasComment("原住民族別");
            entity.Property(e => e.AdAccount)
                .HasMaxLength(50)
                .HasComment("AD帳號");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasComment("地址");
            entity.Property(e => e.AssumeDate).HasComment("到職日");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.Blood)
                .HasMaxLength(50)
                .HasComment("血型");
            entity.Property(e => e.BringNumber).HasComment("撫養人數");
            entity.Property(e => e.CompanyEmail)
                .HasMaxLength(100)
                .HasComment("公司Email");
            entity.Property(e => e.CompanyId).HasComment("公司代碼");
            entity.Property(e => e.CostId).HasComment("費用別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.DeptId).HasComment("部門代碼");
            entity.Property(e => e.DisabilityId).HasComment("身心障礙類別");
            entity.Property(e => e.DisabilityLevel).HasComment("身心障礙等級(1=極重度/2=重度/3=中度/4=輕度)");
            entity.Property(e => e.EmergencyAddress)
                .HasMaxLength(150)
                .HasComment("緊急連絡人地址");
            entity.Property(e => e.EmergencyName)
                .HasMaxLength(100)
                .HasComment("緊急聯絡人");
            entity.Property(e => e.EmergencyPhone)
                .HasMaxLength(100)
                .HasComment("緊急聯絡人電話");
            entity.Property(e => e.EmergencyRelation)
                .HasMaxLength(50)
                .HasComment("緊急連絡人關係");
            entity.Property(e => e.EmpFirstName)
                .HasMaxLength(50)
                .HasComment("名");
            entity.Property(e => e.EmpFirstNameEn)
                .HasMaxLength(100)
                .HasComment("英文名");
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .HasComment("員工編號");
            entity.Property(e => e.EmpLastName)
                .HasMaxLength(50)
                .HasComment("姓");
            entity.Property(e => e.EmpLastNameEn)
                .HasMaxLength(100)
                .HasComment("英文姓");
            entity.Property(e => e.EmpName)
                .HasMaxLength(100)
                .HasComment("姓名");
            entity.Property(e => e.EmpNameEn)
                .HasMaxLength(100)
                .HasComment("英文名");
            entity.Property(e => e.EmpPicPath).HasComment("員工圖檔路徑");
            entity.Property(e => e.EmpTypeId).HasComment("員工別代碼");
            entity.Property(e => e.EndSalary).HasComment("End Salary");
            entity.Property(e => e.F183).HasComment("居留滿183天");
            entity.Property(e => e.ForeignType)
                .HasMaxLength(1)
                .HasComment("外藉身分註記   本人：Y  外籍配偶(含港澳配偶)：1 大陸配偶：2");
            entity.Property(e => e.GovEmp).HasComment("是否為公保人員");
            entity.Property(e => e.GovEmpRetireDate).HasComment("公務人員屆退日期");
            entity.Property(e => e.GovEmpYear)
                .HasComment("任公職年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.GovInsureDate).HasComment("公保加保日期");
            entity.Property(e => e.GovRetireYear)
                .HasComment("舊制退休年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.GradeId).HasComment("職等代碼");
            entity.Property(e => e.Health)
                .HasMaxLength(1)
                .HasComment("健康狀況");
            entity.Property(e => e.HireId).HasComment("雇用別代碼");
            entity.Property(e => e.HistoryDate).HasComment("年資起算日");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(50)
                .HasComment("身分證字號(居留證號)");
            entity.Property(e => e.Introducer).HasMaxLength(50);
            entity.Property(e => e.IntroducerId).HasComment("介紹人代碼");
            entity.Property(e => e.IsShift).HasComment("是否為輪班人員(0=否/1=是)");
            entity.Property(e => e.JobFunctionId).HasComment("職務代碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱代碼");
            entity.Property(e => e.LeaveDate).HasComment("離職日");
            entity.Property(e => e.Married).HasComment("婚姻狀況(true:已婚)");
            entity.Property(e => e.Match).HasComment("職缺媒合");
            entity.Property(e => e.MilitaryId).HasComment("服役別代碼");
            entity.Property(e => e.MilitaryYear)
                .HasComment("兵役年資")
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .HasComment("手機");
            entity.Property(e => e.MoeaEmpType)
                .HasMaxLength(2)
                .HasComment("經濟部快報職工類別");
            entity.Property(e => e.MoeaHireType)
                .HasMaxLength(1)
                .HasComment("經濟部快報受雇分類");
            entity.Property(e => e.NationId).HasComment("國籍代碼");
            entity.Property(e => e.NationType).HasComment("本國人true");
            entity.Property(e => e.NeverHireFlag).HasComment("永不錄用註記");
            entity.Property(e => e.NotifyStatus).HasComment("通知狀態");
            entity.Property(e => e.OnBoardStatus).HasComment("報到狀態(0=未報到/1=已報到/2=放棄報到)");
            entity.Property(e => e.OutJobTitleId).HasComment("外派職稱");
            entity.Property(e => e.PassportName)
                .HasMaxLength(100)
                .HasComment("護照姓名");
            entity.Property(e => e.PersonalEmail)
                .HasMaxLength(100)
                .HasComment("個人Email");
            entity.Property(e => e.PositionId).HasComment("職級代碼");
            entity.Property(e => e.PostId)
                .HasMaxLength(50)
                .HasComment("護照號碼");
            entity.Property(e => e.PresentDate).HasComment("最後現職日期");
            entity.Property(e => e.PrintSort).HasComment("列印順序");
            entity.Property(e => e.RegisterAddress)
                .HasMaxLength(500)
                .HasComment("戶籍地址");
            entity.Property(e => e.RegisterTel)
                .HasMaxLength(50)
                .HasComment("戶籍電話");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.ReportSource)
                .HasMaxLength(50)
                .HasComment("來源");
            entity.Property(e => e.RetireDate).HasComment("屆退日期");
            entity.Property(e => e.SalaryReportDeptId).HasComment("薪資報表歸屬單位");
            entity.Property(e => e.SalaryRoleId).HasComment("薪資角色ID");
            entity.Property(e => e.Sex)
                .HasMaxLength(1)
                .HasComment("性別");
            entity.Property(e => e.SpecialIdentity)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))")
                .HasComment("特殊身分註記");
            entity.Property(e => e.TaxId)
                .HasMaxLength(50)
                .HasComment("稅籍編碼");
            entity.Property(e => e.Tel)
                .HasMaxLength(50)
                .HasComment("電話");
            entity.Property(e => e.TrailDate).HasComment("試用期滿日");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.WorkLocationId).HasComment("工作地點代碼");

            entity.HasOne(d => d.Aborigines).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.AboriginesId)
                .HasConstraintName("FK_EmpReporting_Aborigines");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpReporting_Company");

            entity.HasOne(d => d.Cost).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpReporting_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.EmpReportingDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpReporting_Dept");

            entity.HasOne(d => d.Disability).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.DisabilityId)
                .HasConstraintName("FK_EmpReporting_Disability");

            entity.HasOne(d => d.EmpType).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_EmpReporting_EmpType");

            entity.HasOne(d => d.Grade).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_EmpReporting_Grade");

            entity.HasOne(d => d.Hire).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.HireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpReporting_Hire");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_EmpReporting_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpReportingJobTitles)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_EmpReporting_JobTitle");

            entity.HasOne(d => d.Military).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.MilitaryId)
                .HasConstraintName("FK_EmpReporting_Military");

            entity.HasOne(d => d.Nation).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpReporting_Nation");

            entity.HasOne(d => d.OutJobTitle).WithMany(p => p.EmpReportingOutJobTitles)
                .HasForeignKey(d => d.OutJobTitleId)
                .HasConstraintName("FK_EmpReporting_OutJobTitle");

            entity.HasOne(d => d.Position).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_EmpReporting_Position");

            entity.HasOne(d => d.SalaryReportDept).WithMany(p => p.EmpReportingSalaryReportDepts)
                .HasForeignKey(d => d.SalaryReportDeptId)
                .HasConstraintName("FK_EmpReporting_SalaryReportDept");

            entity.HasOne(d => d.SalaryRole).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.SalaryRoleId)
                .HasConstraintName("FK_EmpReporting_SalaryRole");

            entity.HasOne(d => d.WorkLocation).WithMany(p => p.EmpReportings)
                .HasForeignKey(d => d.WorkLocationId)
                .HasConstraintName("FK_EmpReporting_WorkLocation");
        });

        modelBuilder.Entity<EmpRestReward>(entity =>
        {
            entity.ToTable("EmpRestReward");

            entity.Property(e => e.Id)
                .HasComment("")
                .HasColumnName("ID");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("核定幣別")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CountDate)
                .HasComment("計算時間")
                .HasColumnType("datetime");
            entity.Property(e => e.CountFlag).HasComment("計算flag");
            entity.Property(e => e.CountMsg)
                .HasMaxLength(100)
                .HasComment("計算結果");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("單號");
            entity.Property(e => e.PayDate)
                .HasComment("例外薪資日期")
                .HasColumnType("datetime");
            entity.Property(e => e.PayYm)
                .HasMaxLength(7)
                .HasComment("獎金年月(yyyy/mm)")
                .HasColumnName("PayYM");
            entity.Property(e => e.RestBegin)
                .HasComment("計算日期起")
                .HasColumnType("datetime");
            entity.Property(e => e.RestEnd)
                .HasComment("計算日期迄")
                .HasColumnType("datetime");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.EmpRestRewards)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestReward_Currency");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpRestRewards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestReward_Company");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.EmpRestRewards)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestReward_SalaryItem");
        });

        modelBuilder.Entity<EmpRestRewardDetail>(entity =>
        {
            entity.ToTable("EmpRestRewardDetail");

            entity.Property(e => e.Id)
                .HasComment("")
                .HasColumnName("ID");
            entity.Property(e => e.CanUseCountOrg)
                .HasComment("原可休時數")
                .HasColumnName("CanUseCount_Org");
            entity.Property(e => e.CanUseCountReserve)
                .HasComment("原已休時數")
                .HasColumnName("CanUseCount_reserve");
            entity.Property(e => e.CanUseCountTrans)
                .HasComment("可轉代金時數")
                .HasColumnName("CanUseCount_Trans");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpHolidayId)
                .HasComment("原補休核假檔ID")
                .HasColumnName("EmpHoliday_ID");
            entity.Property(e => e.EmpOverTimeId)
                .HasComment("原加班單ID")
                .HasColumnName("EmpOverTime_ID");
            entity.Property(e => e.EmpRestRewardId)
                .HasComment("補休轉遞延主檔代碼")
                .HasColumnName("EmpRestReward_ID");
            entity.Property(e => e.H1).HasComment("加班轉代金時數1 ");
            entity.Property(e => e.H2).HasComment("加班轉代金時數2 ");
            entity.Property(e => e.H3).HasComment("加班轉代金時數3 ");
            entity.Property(e => e.H4).HasComment("加班轉代金時數4 ");
            entity.Property(e => e.H5).HasComment("加班轉代金時數5 ");
            entity.Property(e => e.HourlyWage).HasComment("時薪");
            entity.Property(e => e.Rate1).HasComment("各級加班費率1");
            entity.Property(e => e.Rate2).HasComment("各級加班費率2");
            entity.Property(e => e.Rate3).HasComment("各級加班費率3");
            entity.Property(e => e.Rate4).HasComment("各級加班費率4");
            entity.Property(e => e.Rate5).HasComment("各級加班費率5");
            entity.Property(e => e.Reward).HasComment("實際代金金額");
            entity.Property(e => e.RewardOrg)
                .HasComment("原代金金額")
                .HasColumnName("Reward_Org");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpRestRewardDetailCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestRewardDetail_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpRestRewardDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestRewardDetail_EmpData");

            entity.HasOne(d => d.EmpHoliday).WithMany(p => p.EmpRestRewardDetails)
                .HasForeignKey(d => d.EmpHolidayId)
                .HasConstraintName("FK_EmpRestRewardDetail_EmpHoliday");

            entity.HasOne(d => d.EmpOverTime).WithMany(p => p.EmpRestRewardDetails)
                .HasForeignKey(d => d.EmpOverTimeId)
                .HasConstraintName("FK_EmpRestRewardDetail_EmpOvertime");

            entity.HasOne(d => d.EmpRestReward).WithMany(p => p.EmpRestRewardDetails)
                .HasForeignKey(d => d.EmpRestRewardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRestRewardDetail_EmpRestReward");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpRestRewardDetailUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpRestRewardDetail_User1");
        });

        modelBuilder.Entity<EmpRetire>(entity =>
        {
            entity.ToTable("EmpRetire");

            entity.HasIndex(e => e.EmpDataId, "UX_EmpRetire_EmpData").IsUnique();

            entity.HasIndex(e => new { e.CompanyId, e.FormNo }, "UX_EmpRetire_FormNo").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.ApplyDate).HasComment("申請日期");
            entity.Property(e => e.AverageSalary).HasComment("平均工資");
            entity.Property(e => e.CalculateTotal).HasComment("試算結果");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CompensationExpression)
                .HasMaxLength(500)
                .HasComment("補償金計算");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.FormNo)
                .HasMaxLength(50)
                .HasComment("表單編號");
            entity.Property(e => e.FormNoEss)
                .HasMaxLength(50)
                .HasComment("ESS申請單號");
            entity.Property(e => e.HistoryDate).HasComment("年資起算日");
            entity.Property(e => e.HistoryDay).HasComment("工作年資(日)");
            entity.Property(e => e.HistoryMonth).HasComment("工作年資(月)");
            entity.Property(e => e.HistoryYear).HasComment("工作年資(年)");
            entity.Property(e => e.IsPayment).HasComment("付款狀態(0=未付款/1=已付款)");
            entity.Property(e => e.IsWorkerToPractitioner).HasComment("是否工友轉從業");
            entity.Property(e => e.Memo).HasComment("備註");
            entity.Property(e => e.PaymentDate).HasComment("付款日期");
            entity.Property(e => e.RetireDate)
                .HasComment("預計退休日")
                .HasColumnType("datetime");
            entity.Property(e => e.RetireExpression)
                .HasMaxLength(500)
                .HasComment("退休金計算");
            entity.Property(e => e.RetireReason)
                .HasMaxLength(100)
                .HasComment("退休原因");
            entity.Property(e => e.RetireType).HasComment("退休類別(10=自行退休/20=屆齡退休)");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態(n=新制/o=舊制)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
            entity.Property(e => e.VoucherNo)
                .HasMaxLength(50)
                .HasComment("傳票號碼");
            entity.Property(e => e.WorkerCompensationFund).HasComment("工友補償金");
            entity.Property(e => e.WorkerRetirementFund).HasComment("工友退休金");

            entity.HasOne(d => d.EmpData).WithOne(p => p.EmpRetire)
                .HasForeignKey<EmpRetire>(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRetire_EmpData");
        });

        modelBuilder.Entity<EmpRetirement>(entity =>
        {
            entity.ToTable("EmpRetirement");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.CompanyRate).HasComment("公司提撥率");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.IdentityType)
                .HasMaxLength(1)
                .HasComment("身份別1:強制提繳/2:自願提繳/3:雇主自願提繳");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.PersonalRate).HasComment("個人提撥率");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpRetirements)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpRetirement_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpRetirements)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpRetirement_UpdateUser");
        });

        modelBuilder.Entity<EmpSalary>(entity =>
        {
            entity.ToTable("EmpSalary");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CalFormula).HasComment("計算公式");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(500)
                .IsFixedLength()
                .HasComment("異動原因");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.Dlidl)
                .HasMaxLength(7)
                .HasComment("直接人員間接人員")
                .HasColumnName("DLIDL");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpTypeId)
                .HasComment("員工別代碼")
                .HasColumnName("EmpType_ID");
            entity.Property(e => e.ExchangeRate).HasComment("匯率");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.GradeId)
                .HasComment("職等代碼")
                .HasColumnName("Grade_ID");
            entity.Property(e => e.HireId)
                .HasComment("雇用別代碼")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.JobFunctionId)
                .HasComment("職務代碼")
                .HasColumnName("JobFunction_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.PaySalary).HasComment("發薪金額");
            entity.Property(e => e.PositionId)
                .HasComment("職級代碼")
                .HasColumnName("Position_ID");
            entity.Property(e => e.RealDeptId)
                .HasComment("部門代碼")
                .HasColumnName("RealDept_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("備註");
            entity.Property(e => e.Salary).HasComment("薪資");
            entity.Property(e => e.SalaryItem)
                .HasMaxLength(2)
                .HasComment("薪資項目");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別代碼")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Cost).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.CostId)
                .HasConstraintName("FK_EmpSalary_Cost");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpSalaryCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSalary_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSalary_EmpData");

            entity.HasOne(d => d.EmpType).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_EmpSalary_EmpType");

            entity.HasOne(d => d.Grade).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_EmpSalary_Grade");

            entity.HasOne(d => d.Hire).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.HireId)
                .HasConstraintName("FK_EmpSalary_Hire");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_EmpSalary_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_EmpSalary_JobTitle");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSalary_Currency");

            entity.HasOne(d => d.Position).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_EmpSalary_Position");

            entity.HasOne(d => d.RealDept).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.RealDeptId)
                .HasConstraintName("FK_EmpSalary_Dept");

            entity.HasOne(d => d.SalaryItemNavigation).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSalary_SalaryItem");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.EmpSalaries)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_EmpSalary_SalaryType");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpSalaryUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpSalary_User1");
        });

        modelBuilder.Entity<EmpSchedule>(entity =>
        {
            entity.ToTable("EmpSchedule");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpScheduleFlag)
                .HasMaxLength(1)
                .HasComment("註記");
            entity.Property(e => e.ScheduleId)
                .HasComment("班表代碼")
                .HasColumnName("Schedule_ID");
            entity.Property(e => e.ScheduleSubId)
                .HasComment("子班表代碼")
                .HasColumnName("ScheduleSub_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpSchedules)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_EmpSchedule_EmpData");

            entity.HasOne(d => d.Schedule).WithMany(p => p.EmpSchedules)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_EmpSchedule_Schedule");

            entity.HasOne(d => d.ScheduleSub).WithMany(p => p.EmpSchedules)
                .HasForeignKey(d => d.ScheduleSubId)
                .HasConstraintName("FK_EmpSchedule_ScheduleSub");
        });

        modelBuilder.Entity<EmpScheduleDetail>(entity =>
        {
            entity.ToTable("EmpScheduleDetail");

            entity.HasIndex(e => new { e.EmpScheduleId, e.ExcuteDate }, "IX_EmpScheduleDetail").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassGroupId)
                .HasComment("班別群組代碼")
                .HasColumnName("ClassGroup_ID");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpScheduleId)
                .HasComment("員工班表主檔代碼")
                .HasColumnName("EmpSchedule_ID");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");

            entity.HasOne(d => d.ClassGroup).WithMany(p => p.EmpScheduleDetails)
                .HasForeignKey(d => d.ClassGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpScheduleDetail_ClassGroup");

            entity.HasOne(d => d.Class).WithMany(p => p.EmpScheduleDetails)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_EmpScheduleDetail_Class");

            entity.HasOne(d => d.EmpSchedule).WithMany(p => p.EmpScheduleDetails)
                .HasForeignKey(d => d.EmpScheduleId)
                .HasConstraintName("FK_EmpScheduleDetail_EmpSchedule");

            entity.HasOne(d => d.Timetable).WithMany(p => p.EmpScheduleDetails)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpScheduleDetail_Timetable");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.EmpScheduleDetails)
                .HasForeignKey(d => d.WorkCalendarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpScheduleDetail_WorkCalendar");
        });

        modelBuilder.Entity<EmpScheduleTime>(entity =>
        {
            entity.ToTable("EmpScheduleTime");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DiningBegin1)
                .HasMaxLength(5)
                .HasComment("用餐時間1(起)");
            entity.Property(e => e.DiningBegin2)
                .HasMaxLength(5)
                .HasComment("用餐時間2(起)");
            entity.Property(e => e.DiningBegin3)
                .HasMaxLength(5)
                .HasComment("用餐時間3(起)");
            entity.Property(e => e.DiningBegin4)
                .HasMaxLength(5)
                .HasComment("用餐時間4(起)");
            entity.Property(e => e.DiningEnd1)
                .HasMaxLength(5)
                .HasComment("用餐時間1(迄)");
            entity.Property(e => e.DiningEnd2)
                .HasMaxLength(5)
                .HasComment("用餐時間2(迄)");
            entity.Property(e => e.DiningEnd3)
                .HasMaxLength(5)
                .HasComment("用餐時間3(迄)");
            entity.Property(e => e.DiningEnd4)
                .HasMaxLength(5)
                .HasComment("用餐時間4(迄)");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpScheduleDetailId)
                .HasComment("員工班表明細ID")
                .HasColumnName("EmpScheduleDetail_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EndTime)
                .HasMaxLength(5)
                .HasComment("結束時間");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.StartDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.StartTime)
                .HasMaxLength(5)
                .HasComment("開始時間");
            entity.Property(e => e.TimeOrder).HasComment("順序");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpScheduleTimes)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpScheduleTime_EmpData");

            entity.HasOne(d => d.EmpScheduleDetail).WithMany(p => p.EmpScheduleTimes)
                .HasForeignKey(d => d.EmpScheduleDetailId)
                .HasConstraintName("FK_EmpScheduleTime_EmpScheduleDetail");
        });

        modelBuilder.Entity<EmpSend>(entity =>
        {
            entity.ToTable("EmpSend");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.SendType)
                .HasMaxLength(1)
                .HasComment("派駐類別(M:總公司/L:當地)");
            entity.Property(e => e.WorkLocationId)
                .HasComment("工作地點代碼")
                .HasColumnName("WorkLocation_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpSends)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSend_EmpData");

            entity.HasOne(d => d.WorkLocation).WithMany(p => p.EmpSends)
                .HasForeignKey(d => d.WorkLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSend_WorkLocation");
        });

        modelBuilder.Entity<EmpSignDept>(entity =>
        {
            entity.ToTable("EmpSignDept");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyCode).HasMaxLength(10);
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.EmployeeNo).HasMaxLength(50);
            entity.Property(e => e.SignDepartmentCode).HasMaxLength(50);
            entity.Property(e => e.SignDepartmentName).HasMaxLength(50);
        });

        modelBuilder.Entity<EmpSocial>(entity =>
        {
            entity.ToTable("EmpSocial");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.PensionInsuranceNo)
                .HasMaxLength(30)
                .HasComment("養老保險手冊編號");
            entity.Property(e => e.SocialSecurityNo)
                .HasMaxLength(30)
                .HasComment("社會保障證號");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpSocials)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSocial_EmpData");
        });

        modelBuilder.Entity<EmpSocialDetail>(entity =>
        {
            entity.ToTable("EmpSocialDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyMoney)
                .HasComment("公司負擔")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FirstJoinFlag).HasComment("首次加入");
            entity.Property(e => e.InsureMoney)
                .HasComment("投保金額")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.PersonalMoney)
                .HasComment("個人負擔")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SocialIdentityId).HasColumnName("SocialIdentity_ID");
            entity.Property(e => e.SocialTypeId).HasColumnName("SocialType_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpSocialDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSocialDetail_EmpData");

            entity.HasOne(d => d.SocialIdentity).WithMany(p => p.EmpSocialDetails)
                .HasForeignKey(d => d.SocialIdentityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSocialDetail_SocialIdentity");

            entity.HasOne(d => d.SocialType).WithMany(p => p.EmpSocialDetails)
                .HasForeignKey(d => d.SocialTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpSocialDetail_SocialType");
        });

        modelBuilder.Entity<EmpStayBack>(entity =>
        {
            entity.ToTable("EmpStayBack");

            entity.Property(e => e.BackDate).HasComment("複職日期");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.StayDate).HasComment("留停日期");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpStayBacks)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpStayBack_EmpData");
        });

        modelBuilder.Entity<EmpTradeUnion>(entity =>
        {
            entity.ToTable("EmpTradeUnion");

            entity.HasIndex(e => new { e.EmpDataId, e.CompanyId }, "UX_EmpTradeUnion").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpTradeUnions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpTradeUnion_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpTradeUnions)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpTradeUnion_EmpData");
        });

        modelBuilder.Entity<EmpTraining>(entity =>
        {
            entity.ToTable("EmpTraining");

            entity.Property(e => e.Id)
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.Appraisal).HasComment("評語");
            entity.Property(e => e.ClassAttribute)
                .HasMaxLength(200)
                .HasComment("開班屬性");
            entity.Property(e => e.ClassName)
                .HasMaxLength(200)
                .HasComment("開班名稱");
            entity.Property(e => e.CourseAttribute)
                .HasMaxLength(200)
                .HasComment("課程屬性");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.PassStatus)
                .HasMaxLength(50)
                .HasComment("通過狀態");
            entity.Property(e => e.TrainingBeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.TrainingEndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.TrainingFee)
                .HasComment("訓練費用")
                .HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TrainingHours).HasComment("訓練總時數");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpTrainings)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpTraining_EmpData");
        });

        modelBuilder.Entity<EmpTransfer>(entity =>
        {
            entity.ToTable("EmpTransfer");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BankId)
                .HasComment("銀行代碼")
                .HasColumnName("Bank_ID");
            entity.Property(e => e.BranchNo)
                .HasMaxLength(20)
                .HasComment("分行碼");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.TransferAccount)
                .HasMaxLength(20)
                .HasComment("轉帳帳號");
            entity.Property(e => e.TransferDate).HasColumnType("datetime");
            entity.Property(e => e.TransferMoney).HasComment("轉帳金額");
            entity.Property(e => e.TransferName)
                .HasMaxLength(30)
                .HasComment("轉帳戶名");

            entity.HasOne(d => d.Bank).WithMany(p => p.EmpTransfers)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("FK_EmpTransfer_Bank");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpTransfers)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_EmpTransfer_EmpData");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.EmpTransfers)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_EmpTransfer_SalaryType");
        });

        modelBuilder.Entity<EmpType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EMP_TYPE");

            entity.ToTable("EmpType");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_EmpType").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("員工類別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("員工類別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpType_Company");
        });

        modelBuilder.Entity<EmpWorkAdjust>(entity =>
        {
            entity.ToTable("EmpWorkAdjust");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.AdjustAmount).HasComment("調整時數");
            entity.Property(e => e.AdjustContext)
                .HasMaxLength(200)
                .HasComment("調整內容");
            entity.Property(e => e.ApprovedFlag)
                .HasMaxLength(1)
                .HasComment("核准註記");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckFlag).HasComment("檢查註記");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.CutTime).HasComment("用餐時間");
            entity.Property(e => e.EatFee).HasComment("誤餐費");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpScheduleDetailId)
                .HasComment("員工班表明細ID")
                .HasColumnName("EmpScheduleDetail_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.H1).HasComment("免稅加班時數");
            entity.Property(e => e.H2).HasComment("免稅加班時數");
            entity.Property(e => e.H3).HasComment("免稅加班時數");
            entity.Property(e => e.H4).HasComment("免稅加班時數");
            entity.Property(e => e.H5).HasComment("免稅加班時數");
            entity.Property(e => e.HaveDinning)
                .HasMaxLength(1)
                .HasComment("是否用餐");
            entity.Property(e => e.OffType).HasMaxLength(1);
            entity.Property(e => e.OvertimeApplication).HasComment("加班申請時數");
            entity.Property(e => e.OvertimeId)
                .HasComment("加班原因代碼")
                .HasColumnName("Overtime_ID");
            entity.Property(e => e.OvertimeReal).HasComment("加班實際時數");
            entity.Property(e => e.PayFlag)
                .HasMaxLength(1)
                .HasComment("已付款註記");
            entity.Property(e => e.Rate1).HasComment("各級加班費率");
            entity.Property(e => e.Rate2).HasComment("各級加班費率");
            entity.Property(e => e.Rate3).HasComment("各級加班費率");
            entity.Property(e => e.Rate4).HasComment("各級加班費率");
            entity.Property(e => e.Rate5).HasComment("各級加班費率");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.RestAmount).HasComment("補休時數");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.SupportDeptId)
                .HasComment("出勤部門代碼")
                .HasColumnName("SupportDept_ID");
            entity.Property(e => e.Th1)
                .HasComment("應稅加班時數")
                .HasColumnName("TH1");
            entity.Property(e => e.Th2)
                .HasComment("應稅加班時數")
                .HasColumnName("TH2");
            entity.Property(e => e.Th3)
                .HasComment("應稅加班時數")
                .HasColumnName("TH3");
            entity.Property(e => e.Th4)
                .HasComment("應稅加班時數")
                .HasColumnName("TH4");
            entity.Property(e => e.Th5)
                .HasComment("應稅加班時數")
                .HasColumnName("TH5");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.ToRest).HasComment("是否轉補休");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WorkAdjustType)
                .HasMaxLength(10)
                .HasComment("調整類別");
            entity.Property(e => e.WorkFlag).HasComment("是否需工作");
            entity.Property(e => e.WorkHours).HasComment("工作時數");

            entity.HasOne(d => d.Absent).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.AbsentId)
                .HasConstraintName("FK_EmpWorkAdjust_Absent");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpWorkAdjustCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWorkAdjust_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWorkAdjust_EmpData");

            entity.HasOne(d => d.EmpScheduleDetail).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.EmpScheduleDetailId)
                .HasConstraintName("FK_EmpWorkAdjust_EmpScheduleDetail");

            entity.HasOne(d => d.Overtime).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.OvertimeId)
                .HasConstraintName("FK_EmpWorkAdjust_Overtime");

            entity.HasOne(d => d.SupportDept).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.SupportDeptId)
                .HasConstraintName("FK_EmpWorkAdjust_Dept");

            entity.HasOne(d => d.Timetable).WithMany(p => p.EmpWorkAdjusts)
                .HasForeignKey(d => d.TimetableId)
                .HasConstraintName("FK_EmpWorkAdjust_Timetable");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpWorkAdjustUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpWorkAdjust_User1");
        });

        modelBuilder.Entity<EmpWriteOffAbsent>(entity =>
        {
            entity.ToTable("EmpWriteOffAbsent");

            entity.HasIndex(e => new { e.CompanyId, e.WriteOffFormNo }, "IX_EmpWriteOffAbsent").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CalculatedNumber).HasComment("計算單位數");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.MinNumber).HasComment("沖銷假別的最小計算數");
            entity.Property(e => e.RecognizedDate)
                .HasComment("沖銷日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark).HasComment("備註");
            entity.Property(e => e.Unit)
                .HasMaxLength(1)
                .HasComment("單位");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId).HasColumnName("UpdateUser_ID");
            entity.Property(e => e.WriteOffAbsentId)
                .HasComment("沖銷假別")
                .HasColumnName("WriteOffAbsent_ID");
            entity.Property(e => e.WriteOffEndDate).HasColumnType("datetime");
            entity.Property(e => e.WriteOffFormNo)
                .HasMaxLength(15)
                .HasComment("沖銷批號");

            entity.HasOne(d => d.Company).WithMany(p => p.EmpWriteOffAbsents)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsent_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.EmpWriteOffAbsentCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsent_User");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.EmpWriteOffAbsentUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_EmpWriteOffAbsent_User1");

            entity.HasOne(d => d.WriteOffAbsent).WithMany(p => p.EmpWriteOffAbsents)
                .HasForeignKey(d => d.WriteOffAbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsent_Absent");
        });

        modelBuilder.Entity<EmpWriteOffAbsentDetail>(entity =>
        {
            entity.ToTable("EmpWriteOffAbsentDetail");

            entity.HasIndex(e => new { e.OverdraftEmpAbsentId, e.OverdraftEmpWorkAdjustId, e.EmpDataId, e.WritenOffEmpWorkAdjustId }, "IX_EmpWriteOffAbsentDetail").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpWriteOffAbsentId)
                .HasComment("沖銷主檔編號")
                .HasColumnName("EmpWriteOffAbsent_ID");
            entity.Property(e => e.LaveAmount).HasComment("未沖銷預支假時數");
            entity.Property(e => e.OverdraftAmount).HasComment("預支時數");
            entity.Property(e => e.OverdraftEmpAbsentId)
                .HasComment("員工預支假單編號")
                .HasColumnName("OverdraftEmpAbsent_ID");
            entity.Property(e => e.OverdraftEmpWorkAdjustId)
                .HasComment("員工沖銷假單編號")
                .HasColumnName("OverdraftEmpWorkAdjust_ID");
            entity.Property(e => e.WritenOffAmount).HasComment("沖銷時數");
            entity.Property(e => e.WritenOffEmpWorkAdjustId)
                .HasComment("沖銷員工追補假檔編號")
                .HasColumnName("WritenOffEmpWorkAdjust_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.EmpWriteOffAbsentDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsentDetail_EmpData");

            entity.HasOne(d => d.EmpWriteOffAbsent).WithMany(p => p.EmpWriteOffAbsentDetails)
                .HasForeignKey(d => d.EmpWriteOffAbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsentDetail_EmpWriteOffAbsent");

            entity.HasOne(d => d.OverdraftEmpAbsent).WithMany(p => p.EmpWriteOffAbsentDetails)
                .HasForeignKey(d => d.OverdraftEmpAbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpWriteOffAbsentDetail_EmpAbsent");

            entity.HasOne(d => d.OverdraftEmpWorkAdjust).WithMany(p => p.EmpWriteOffAbsentDetailOverdraftEmpWorkAdjusts)
                .HasForeignKey(d => d.OverdraftEmpWorkAdjustId)
                .HasConstraintName("FK_EmpWriteOffAbsentDetail_EmpWorkAdjust");

            entity.HasOne(d => d.WritenOffEmpWorkAdjust).WithMany(p => p.EmpWriteOffAbsentDetailWritenOffEmpWorkAdjusts)
                .HasForeignKey(d => d.WritenOffEmpWorkAdjustId)
                .HasConstraintName("FK_EmpWriteOffAbsentDetail_EmpWorkAdjust1");
        });

        modelBuilder.Entity<ErmOption>(entity =>
        {
            entity.ToTable("ErmOption");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CreateDate)
                .HasComment("資料建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("資料建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.ErmOptionGroupId)
                .HasComment("招募代碼群組")
                .HasColumnName("ErmOptionGroup_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Sort).HasComment("排序");
            entity.Property(e => e.UpdateDate)
                .HasComment("資料更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("資料更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.ErmOptionGroup).WithMany(p => p.ErmOptions)
                .HasForeignKey(d => d.ErmOptionGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ErmOption_ErmOptionGroup");
        });

        modelBuilder.Entity<ErmOptionGroup>(entity =>
        {
            entity.ToTable("ErmOptionGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別")
                .HasColumnName("Company_ID");
            entity.Property(e => e.IsAdmin).HasComment("管理者專用");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.Company).WithMany(p => p.ErmOptionGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ErmOptionGroup_ErmOptionGroup");
        });

        modelBuilder.Entity<ExcelSetting>(entity =>
        {
            entity.ToTable("ExcelSetting");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("自動流水號")
                .HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .HasComment("檔案名稱");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasComment("名稱");
            entity.Property(e => e.NewName)
                .HasMaxLength(100)
                .HasComment("新名稱");
        });

        modelBuilder.Entity<ExchangeRate>(entity =>
        {
            entity.ToTable("ExchangeRate");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.CurrencyId).HasComment("幣別識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.ExchangeRate1)
                .HasComment("匯率")
                .HasColumnName("ExchangeRate");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Currency).WithMany(p => p.ExchangeRates)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExchangeRate_Currency");
        });

        modelBuilder.Entity<ExpenseItem>(entity =>
        {
            entity.ToTable("ExpenseItem");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("費用項目代碼");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(50)
                .HasComment("公司代碼");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(50)
                .HasComment("會計科目")
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glname)
                .HasMaxLength(128)
                .HasComment("會計科目名稱")
                .HasColumnName("GLName");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("費用項目名稱");
            entity.Property(e => e.Remark).HasComment("備註");
        });

        modelBuilder.Entity<FollowDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FollowDate)
                .HasComment("追蹤日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Follower).HasComment("追蹤人員");
            entity.Property(e => e.Note).HasComment("註記");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");

            entity.HasOne(d => d.FollowerNavigation).WithMany(p => p.FollowData)
                .HasForeignKey(d => d.Follower)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FollowData_EmpData");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.FollowData)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FollowData_RecruitData");
        });

        modelBuilder.Entity<Function>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FUNCTION");

            entity.ToTable("Function");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Enabled).HasComment("有效");
            entity.Property(e => e.Layers).HasComment("層級");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasComment("選單名稱");
            entity.Property(e => e.ParentId).HasComment("上層節點代碼");
            entity.Property(e => e.RouterGroup)
                .HasMaxLength(50)
                .HasComment("群組");
            entity.Property(e => e.RouterName)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.RouterPath)
                .HasMaxLength(100)
                .HasComment("程式路徑");
            entity.Property(e => e.Sort).HasComment("排序");
        });

        modelBuilder.Entity<GlobalNumber>(entity =>
        {
            entity.ToTable("GlobalNumber");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AutoFlag).HasComment("自動註記");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CurrentNumber).HasComment("目前編號");
            entity.Property(e => e.CurrentPreFix)
                .HasMaxLength(50)
                .HasComment("目前前置");
            entity.Property(e => e.InitialNumber).HasComment("起始值");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.GlobalNumbers)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GlobalNumber_Company");
        });

        modelBuilder.Entity<GlobalNumberCurrent>(entity =>
        {
            entity.ToTable("GlobalNumberCurrent");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CurrentNo).HasComment("目前編號");
            entity.Property(e => e.GlobalNumberId)
                .HasComment("公用序號檔代碼")
                .HasColumnName("GlobalNumber_ID");
            entity.Property(e => e.PreFix)
                .HasMaxLength(10)
                .HasComment("前置");

            entity.HasOne(d => d.GlobalNumber).WithMany(p => p.GlobalNumberCurrents)
                .HasForeignKey(d => d.GlobalNumberId)
                .HasConstraintName("FK_GlobalNumberCurrent_GlobalNumber");
        });

        modelBuilder.Entity<GlobalNumberRule>(entity =>
        {
            entity.ToTable("GlobalNumberRule");

            entity.Property(e => e.DisplayFlag).HasComment("顯示註記");
            entity.Property(e => e.GlobalNumberId).HasComment("公用序號檔代碼");
            entity.Property(e => e.SectionCode)
                .HasMaxLength(4)
                .HasComment("區段代碼");
            entity.Property(e => e.SectionLength).HasComment("區段長度");
            entity.Property(e => e.SectionNo).HasComment("區段編號");

            entity.HasOne(d => d.GlobalNumber).WithMany(p => p.GlobalNumberRules)
                .HasForeignKey(d => d.GlobalNumberId)
                .HasConstraintName("FK_GlobalNumberRule_GlobalNumber");
        });

        modelBuilder.Entity<GovGrade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GovGrade__3214EC0731EBBE5B");

            entity.ToTable("GovGrade", tb => tb.HasComment("官職等標準檔"));

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("官職等代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("官職等名稱");
            entity.Property(e => e.OfficialRank).HasComment("官等(委任=1/薦任=2/簡任=3/士(生)級=4)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.GovGrades)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GovGrade_Company");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GRADE");

            entity.ToTable("Grade");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Grade").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職等代碼");
            entity.Property(e => e.CompanyAvg).HasComment("公司平均薪資");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CompanyLow).HasComment("公司最低薪資");
            entity.Property(e => e.CompanyMax).HasComment("公司最高薪資");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.GradeLevel).HasComment("職等級數");
            entity.Property(e => e.MarketAvg).HasComment("市場平均薪資");
            entity.Property(e => e.MarketLow).HasComment("市場最低薪資");
            entity.Property(e => e.MarketMax).HasComment("市場最高薪資");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職等名稱");
            entity.Property(e => e.OfficialRank).HasComment("官等(委任=1/薦任=2/簡任=3)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Grades)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grade_Company");
        });

        modelBuilder.Entity<GroupInsure>(entity =>
        {
            entity.ToTable("GroupInsure");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.CompanyUnit)
                .HasMaxLength(2)
                .HasComment("'元'代碼為 \"m\" ; '%' 代碼為 \"p\"");
            entity.Property(e => e.EmpMoney).HasComment("員工負擔");
            entity.Property(e => e.EmpUnit)
                .HasMaxLength(2)
                .HasComment("'元'代碼為 \"m\" ; '%' 代碼為 \"p\"");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InsuranceId)
                .HasComment("保險公司")
                .HasColumnName("Insurance_ID");
            entity.Property(e => e.MemberMoney).HasComment("眷屬負擔");
            entity.Property(e => e.MemberUnit)
                .HasMaxLength(2)
                .HasComment("'年'代碼為 \"y\" ; '月' 代碼為 \"m\"");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.PayMoney).HasComment("給付金額");
            entity.Property(e => e.PayUnit)
                .HasMaxLength(2)
                .HasComment("次= 't' ;  日='d'");
            entity.Property(e => e.PayWay)
                .HasMaxLength(2)
                .HasComment("給付方式");
            entity.Property(e => e.Rate).HasComment("費率");

            entity.HasOne(d => d.Company).WithMany(p => p.GroupInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GroupInsure_Company");

            entity.HasOne(d => d.Insurance).WithMany(p => p.GroupInsures)
                .HasForeignKey(d => d.InsuranceId)
                .HasConstraintName("FK_GroupInsure_Insurance");
        });

        modelBuilder.Entity<HeadCount>(entity =>
        {
            entity.ToTable("HeadCount");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CostId).HasColumnName("Cost_ID");
            entity.Property(e => e.DeptId).HasColumnName("Dept_ID");
            entity.Property(e => e.EmpDataId).HasColumnName("EmpData_ID");
            entity.Property(e => e.Hcactual).HasColumnName("HCActual");
            entity.Property(e => e.Hcbudget).HasColumnName("HCBudget");
            entity.Property(e => e.HclastYear).HasColumnName("HCLastYear");
            entity.Property(e => e.Hcmonth)
                .HasMaxLength(7)
                .HasColumnName("HCMonth");
            entity.Property(e => e.HireId).HasColumnName("Hire_ID");
            entity.Property(e => e.MjheadCount).HasColumnName("MJHeadCount");
            entity.Property(e => e.Pfteactual).HasColumnName("PFTEActual");
            entity.Property(e => e.PftelastYear).HasColumnName("PFTELastYear");
            entity.Property(e => e.Tfteactual).HasColumnName("TFTEActual");
            entity.Property(e => e.Tftebudget).HasColumnName("TFTEBudget");
            entity.Property(e => e.TftelastYear).HasColumnName("TFTELastYear");
            entity.Property(e => e.Ufteoffinlieu).HasColumnName("UFTEoffinlieu");
            entity.Property(e => e.UftepaidLeave).HasColumnName("UFTEPaidLeave");
            entity.Property(e => e.Uftevacation).HasColumnName("UFTEVacation");

            entity.HasOne(d => d.Cost).WithMany(p => p.HeadCounts)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HeadCount_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.HeadCounts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HeadCount_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.HeadCounts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HeadCount_EmpData");

            entity.HasOne(d => d.Hire).WithMany(p => p.HeadCounts)
                .HasForeignKey(d => d.HireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HeadCount_Hire");
        });

        modelBuilder.Entity<HealthAdd>(entity =>
        {
            entity.ToTable("HealthAdd");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyFeeRate).HasComment("公司負擔比率");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(50)
                .HasComment("電子郵件信箱");
            entity.Property(e => e.ContactName)
                .HasMaxLength(50)
                .HasComment("聯絡人姓名");
            entity.Property(e => e.ContactTel)
                .HasMaxLength(30)
                .HasComment("聯絡電話");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼(停用)")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Multiple).HasComment("減免投保金額倍數");
            entity.Property(e => e.PersonlFeeRate).HasComment("個人負擔比率");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.HealthAdds)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthAdd_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.HealthAddCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthAdd_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.HealthAdds)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_HealthAdd_EmpData");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.HealthAddUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_HealthAdd_User1");
        });

        modelBuilder.Entity<HealthCompare>(entity =>
        {
            entity.ToTable("HealthCompare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AddChange)
                .HasMaxLength(10)
                .HasComment("追溯異動");
            entity.Property(e => e.AddCompanyMoney).HasComment("追溯更調保費(單位負擔)");
            entity.Property(e => e.AddHealthMoney).HasComment("自付保費合計");
            entity.Property(e => e.AddMoney).HasComment("追溯更調保費(合計)");
            entity.Property(e => e.AddPersonalMoney).HasComment("追溯更調保費(自付)");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.CareerBeginYearMonth)
                .HasMaxLength(7)
                .HasComment("起始年月");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.CostMark)
                .HasMaxLength(30)
                .HasComment("計費註記");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasComment("員工姓名");
            entity.Property(e => e.EmpNameMark)
                .HasMaxLength(30)
                .HasComment("被保險人長姓名註記");
            entity.Property(e => e.HealthMoney).HasComment("本月保費(合計) ");
            entity.Property(e => e.HealthNo)
                .HasMaxLength(30)
                .HasComment("健保投保單位代碼");
            entity.Property(e => e.HealthYearMonth)
                .HasMaxLength(7)
                .HasComment("健保投保年月");
            entity.Property(e => e.IdentityType)
                .HasMaxLength(10)
                .HasComment("身份別");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.Insure).HasComment("投保金額");
            entity.Property(e => e.MemNum).HasComment("眷屬數");
            entity.Property(e => e.MemberName)
                .HasMaxLength(50)
                .HasComment("成員姓名");
            entity.Property(e => e.MemberNameMark)
                .HasMaxLength(30)
                .HasComment("眷屬長姓名註記   ");
            entity.Property(e => e.PayYearMonth)
                .HasMaxLength(7)
                .HasComment("計費年月");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.Sort)
                .HasMaxLength(7)
                .HasComment("排序");
            entity.Property(e => e.TransMark)
                .HasMaxLength(10)
                .HasComment("異動別");

            entity.HasOne(d => d.Company).WithMany(p => p.HealthCompares)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthCompare_Company");
        });

        modelBuilder.Entity<HealthInsure>(entity =>
        {
            entity.ToTable("HealthInsure");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.HealthInsureNo)
                .HasMaxLength(2)
                .HasComment("投保級距");
            entity.Property(e => e.Insure).HasComment("投保金額");
            entity.Property(e => e.SalaryMax).HasComment("薪資上限");
            entity.Property(e => e.SalaryMin).HasComment("薪資下限");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.HealthInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthInsure_Company");
        });

        modelBuilder.Entity<HealthRate>(entity =>
        {
            entity.ToTable("HealthRate");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AvgPeople).HasComment("平均眷口數");
            entity.Property(e => e.BossEmpRate).HasComment("員工負擔比例(雇主)");
            entity.Property(e => e.BossGoverRate).HasComment("政府負擔比例(雇主)");
            entity.Property(e => e.BossHirerRate).HasComment("雇主負擔比例(雇主)");
            entity.Property(e => e.BossRate).HasComment("費率(雇主)");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpRate).HasComment("員工負擔比例(受雇者)");
            entity.Property(e => e.GoverRate).HasComment("政府負擔比例(受雇者)");
            entity.Property(e => e.HirerRate).HasComment("雇主負擔比例(受雇者)");
            entity.Property(e => e.MostPeople).HasComment("最大眷口數");
            entity.Property(e => e.Rate).HasComment("費率");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.HealthRates)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_HealthRate_Company");
        });

        modelBuilder.Entity<HealthRateExp>(entity =>
        {
            entity.ToTable("HealthRateExp");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.InsureBegin).HasComment("投保金額(起)");
            entity.Property(e => e.InsureEnd).HasComment("投保金額(迄)");
            entity.Property(e => e.Rate).HasComment("補助費率");
            entity.Property(e => e.Subsidy).HasComment("政府補助");

            entity.HasOne(d => d.Company).WithMany(p => p.HealthRateExps)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthRateExp_Company");
        });

        modelBuilder.Entity<HealthRateWork>(entity =>
        {
            entity.ToTable("HealthRateWork");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AvgPeople).HasComment("平均眷口數");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.BossEmpRate).HasComment("員工負擔比例(雇主)");
            entity.Property(e => e.BossGoverRate).HasComment("政府負擔比例(雇主)");
            entity.Property(e => e.BossHirerRate).HasComment("雇主負擔比例(雇主)");
            entity.Property(e => e.BossRate).HasComment("費率(雇主)");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EmpRate).HasComment("員工負擔比例(受雇者)");
            entity.Property(e => e.EndDate).HasComment("失效日");
            entity.Property(e => e.GoverRate).HasComment("政府負擔比例(受雇者)");
            entity.Property(e => e.HirerRate).HasComment("雇主負擔比例(受雇者)");
            entity.Property(e => e.MostPeople).HasComment("最大眷口數");
            entity.Property(e => e.Rate).HasComment("費率");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.HealthRateWorkCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_HealthRateWork_CreateUser");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.HealthRateWorkUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_HealthRateWork_UpdateUser");
        });

        modelBuilder.Entity<Hire>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HIRE");

            entity.ToTable("Hire");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Hire").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("雇用別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("雇用別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Hires)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Hire_Company");
        });

        modelBuilder.Entity<IncomeTaxAdjust>(entity =>
        {
            entity.ToTable("IncomeTaxAdjust");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.ExcuteDate)
                .HasComment("發薪日")
                .HasColumnType("datetime");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYearMonth)
                .HasMaxLength(6)
                .HasComment("所得年月");
            entity.Property(e => e.PayClearAmount).HasComment("給付淨額");
            entity.Property(e => e.PayTotalAmount).HasComment("給付總額");
            entity.Property(e => e.Pnid)
                .HasComment("PNID")
                .HasColumnName("PNID");
            entity.Property(e => e.TaxAmount).HasComment("扣繳稅額");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxAdjusts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxAdjust_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.IncomeTaxAdjustCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxAdjust_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.IncomeTaxAdjusts)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxAdjust_EmpData");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.IncomeTaxAdjusts)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxAdjust_IncomeTaxType");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.IncomeTaxAdjusts)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxAdjust_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.IncomeTaxAdjustUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_IncomeTaxAdjust_User1");
        });

        modelBuilder.Entity<IncomeTaxCycle>(entity =>
        {
            entity.ToTable("IncomeTaxCycle");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("所得開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("資料建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("資料建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EndDate)
                .HasComment("所得結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("彙總批號");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定註記");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料主檔代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("資料更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("資料更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxCycle_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.IncomeTaxCycleCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxCycle_User");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.IncomeTaxCycleUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_IncomeTaxCycle_User1");
        });

        modelBuilder.Entity<IncomeTaxDeal>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("IncomeTaxDeal");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CareerTypeId).HasColumnName("CareerType_ID");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasColumnName("IDNumber");
            entity.Property(e => e.IncomeTaxTypeId).HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYear).HasMaxLength(4);
            entity.Property(e => e.IncomeYearMonth).HasMaxLength(6);
            entity.Property(e => e.PayDate).HasColumnType("datetime");
            entity.Property(e => e.SalaryFormNo).HasMaxLength(15);
            entity.Property(e => e.TaxAreaId).HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo).HasMaxLength(15);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId).HasColumnName("UpdateUser_ID");
            entity.Property(e => e.UserDef)
                .HasMaxLength(12)
                .HasComment("自定欄位(所得格式為51，房屋稅藉編碼)");

            entity.HasOne(d => d.CareerType).WithMany(p => p.IncomeTaxDeals)
                .HasForeignKey(d => d.CareerTypeId)
                .HasConstraintName("FK_IncomeTaxDeal_CareerType");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxDeals)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxDeal_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.IncomeTaxDeals)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxDeal_User");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.IncomeTaxDeals)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxDeal_IncomeTaxType");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.IncomeTaxDeals)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxDeal_TaxArea");
        });

        modelBuilder.Entity<IncomeTaxPerson>(entity =>
        {
            entity.ToTable("IncomeTaxPerson");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址");
            entity.Property(e => e.AssumeDate).HasColumnType("datetime");
            entity.Property(e => e.CareerTypeId).HasColumnName("CareerType_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.IncomeYear).HasMaxLength(4);
            entity.Property(e => e.LeaveDate).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(32)
                .HasComment("名稱");
            entity.Property(e => e.NameEn).HasMaxLength(32);
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.PayFlag).HasComment("已付款");
            entity.Property(e => e.PayerType)
                .HasMaxLength(1)
                .HasComment("扣繳人身分別(Y:員工/N:非員工/C:公司)");
            entity.Property(e => e.RegisterAddress).HasMaxLength(150);
            entity.Property(e => e.Sex)
                .HasMaxLength(1)
                .HasComment("性別");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅藉資料ID")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo).HasMaxLength(15);
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CareerType).WithMany(p => p.IncomeTaxPeople)
                .HasForeignKey(d => d.CareerTypeId)
                .HasConstraintName("FK_IncomeTaxPerson_CareerType");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxPeople)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxPerson_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.IncomeTaxPersonCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxPerson_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.IncomeTaxPeople)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_IncomeTaxPerson_EmpData");

            entity.HasOne(d => d.Nation).WithMany(p => p.IncomeTaxPeople)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxPerson_Nation");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.IncomeTaxPeople)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxPerson_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.IncomeTaxPersonUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_IncomeTaxPerson_User1");
        });

        modelBuilder.Entity<IncomeTaxRank>(entity =>
        {
            entity.ToTable("IncomeTaxRank");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.RankMax).HasComment("薪資上限");
            entity.Property(e => e.RankMin).HasComment("薪資下限");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxRanks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxRank_Company");
        });

        modelBuilder.Entity<IncomeTaxRate>(entity =>
        {
            entity.ToTable("IncomeTaxRate");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.GradeMax).HasComment("等級上限");
            entity.Property(e => e.GradeMin).HasComment("等級下限");
            entity.Property(e => e.ProgressiveMargin).HasComment("累進保證金");
            entity.Property(e => e.TaxRate).HasComment("扣繳率");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxRates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxRate_Company");
        });

        modelBuilder.Entity<IncomeTaxSum>(entity =>
        {
            entity.ToTable("IncomeTaxSum");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.CareerTypeId).HasColumnName("CareerType_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CopiesCount).HasComment("份數");
            entity.Property(e => e.EndTransNumber)
                .HasMaxLength(12)
                .HasComment("AUT流水號迄");
            entity.Property(e => e.IncomeTax).HasComment("扣繳稅額");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定註記");
            entity.Property(e => e.RetireAmount).HasComment("勞退金額");
            entity.Property(e => e.StartTransNumber)
                .HasMaxLength(12)
                .HasComment("AUT流水號起");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo)
                .HasMaxLength(15)
                .HasComment("所得稅彙總批號");
            entity.Property(e => e.TaxType)
                .HasMaxLength(4)
                .HasComment("所得稅類別代碼");
            entity.Property(e => e.TaxableIncome).HasComment("應稅金額");

            entity.HasOne(d => d.CareerType).WithMany(p => p.IncomeTaxSums)
                .HasForeignKey(d => d.CareerTypeId)
                .HasConstraintName("FK_IncomeTaxSum_CareerType");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxSums)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxSum_Company");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.IncomeTaxSums)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxSum_IncomeTaxType");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.IncomeTaxSums)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxSum_TaxArea");
        });

        modelBuilder.Entity<IncomeTaxTran>(entity =>
        {
            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.ApplyDate)
                .HasComment("扣繳日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ArchiveType)
                .HasMaxLength(1)
                .HasComment("彙總型態(A:年度/F:提前)");
            entity.Property(e => e.Aut)
                .HasMaxLength(12)
                .HasComment("所得彙總資料明細編號")
                .HasColumnName("AUT");
            entity.Property(e => e.CareerTypeId).HasColumnName("CareerType_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("資料建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("資料建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號/統一編號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.IncomeTax).HasComment("扣繳稅額");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定註記");
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.PayAmount).HasComment("給付總額");
            entity.Property(e => e.PayerAddress)
                .HasMaxLength(100)
                .HasComment("所得人地址");
            entity.Property(e => e.PayerName)
                .HasMaxLength(50)
                .HasComment("所得人姓名");
            entity.Property(e => e.PayerType)
                .HasMaxLength(1)
                .HasComment("所得人身分別(Y:員工/N:非員工/C:公司)");
            entity.Property(e => e.RetireAmount).HasComment("勞退金額");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料主檔代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo)
                .HasMaxLength(15)
                .HasComment("所得稅彙總批號");
            entity.Property(e => e.TaxRate).HasComment("扣稅率");
            entity.Property(e => e.TaxableIncome).HasComment("應稅金額");
            entity.Property(e => e.UpdateDate)
                .HasComment("資料更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("資料更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.UserDef)
                .HasMaxLength(12)
                .HasComment("自定欄位(所得格式為51，房屋稅藉編碼)");

            entity.HasOne(d => d.CareerType).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.CareerTypeId)
                .HasConstraintName("FK_IncomeTaxTrans_CareerType");

            entity.HasOne(d => d.Company).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxTrans_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.IncomeTaxTranCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxTrans_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_IncomeTaxTrans_EmpData");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxTrans_IncomeTaxType");

            entity.HasOne(d => d.Nation).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxTrans_Nation");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.IncomeTaxTrans)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncomeTaxTrans_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.IncomeTaxTranUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_IncomeTaxTrans_User1");
        });

        modelBuilder.Entity<IncomeTaxType>(entity =>
        {
            entity.ToTable("IncomeTaxType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUser_ID");
            entity.Property(e => e.RemarkFlag).HasMaxLength(1);
            entity.Property(e => e.SerialCode).HasMaxLength(1);
            entity.Property(e => e.TaxDesc).HasMaxLength(50);
            entity.Property(e => e.TaxType).HasMaxLength(1);
            entity.Property(e => e.TaxTypeCode).HasMaxLength(2);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId).HasColumnName("UpdateUser_ID");
        });

        modelBuilder.Entity<Insurance>(entity =>
        {
            entity.ToTable("Insurance");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Insurances)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Insurance_Company");
        });

        modelBuilder.Entity<InsureCompare>(entity =>
        {
            entity.ToTable("InsureCompare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BillPersonalMoney).HasComment("帳單個人負擔");
            entity.Property(e => e.BillompanyMoney).HasComment("帳單公司負擔");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.InsureType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("保險類別");
            entity.Property(e => e.InsureYearMonth)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasComment("保險年月");
            entity.Property(e => e.PreCompanyMoney).HasComment("實際公司負擔");
            entity.Property(e => e.PrePersonalMoney).HasComment("實際個人負擔");

            entity.HasOne(d => d.EmpData).WithMany(p => p.InsureCompares)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InsureCompare_EmpData");
        });

        modelBuilder.Entity<InsureCondition>(entity =>
        {
            entity.ToTable("InsureCondition");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AmountMax).HasComment("補助上限金額");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.FeeReduce).HasComment("減免比率");
            entity.Property(e => e.InsureType)
                .HasMaxLength(1)
                .HasComment("投保類別");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("投保條件名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.InsureConditions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InsureCondition_Company");
        });

        modelBuilder.Entity<InterviewDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DeliveryDataId)
                .HasComment("送件紀錄ID")
                .HasColumnName("DeliveryData_ID");
            entity.Property(e => e.ExpectedDate)
                .HasComment("預計可上班日")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpectedSalary).HasComment("期望待遇");
            entity.Property(e => e.InterviewDate)
                .HasComment("面試日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InterviewResultsId)
                .HasComment("面試結果")
                .HasColumnName("InterviewResults_ID");
            entity.Property(e => e.Interviewer).HasComment("面試官");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .HasComment("註記");
            entity.Property(e => e.Notice)
                .HasMaxLength(500)
                .HasComment("通知內容");
            entity.Property(e => e.NoticeDate)
                .HasComment("結果通知日期")
                .HasColumnType("datetime");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");

            entity.HasOne(d => d.DeliveryData).WithMany(p => p.InterviewData)
                .HasForeignKey(d => d.DeliveryDataId)
                .HasConstraintName("FK_InterviewData_DeliveryData");

            entity.HasOne(d => d.InterviewResults).WithMany(p => p.InterviewData)
                .HasForeignKey(d => d.InterviewResultsId)
                .HasConstraintName("FK_InterviewData_ErmOption");

            entity.HasOne(d => d.InterviewerNavigation).WithMany(p => p.InterviewData)
                .HasForeignKey(d => d.Interviewer)
                .HasConstraintName("FK_InterviewData_EmpData");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.InterviewData)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InterviewData_RecruitData");
        });

        modelBuilder.Entity<InterviewRecord>(entity =>
        {
            entity.ToTable("InterviewRecord");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.InterviewDate)
                .HasComment("面試日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InterviewResults)
                .HasMaxLength(2)
                .HasComment("面試結果");
            entity.Property(e => e.Interviewer)
                .HasMaxLength(50)
                .HasComment("面試官");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .HasComment("註記");
            entity.Property(e => e.NoticeDate)
                .HasComment("結果通知日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmpData).WithMany(p => p.InterviewRecords)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InterviewRecord_EmpData");
        });

        modelBuilder.Entity<JobFunction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JOB_FUNCTION");

            entity.ToTable("JobFunction");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_JobFunction").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職務名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.JobFunctions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobFunction_Company");
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JOB_TITLE");

            entity.ToTable("JobTitle");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_JobTitle").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職稱代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.GovEmp).HasComment("公務人員選項");
            entity.Property(e => e.GradeEndId).HasComment("職等(迄)");
            entity.Property(e => e.GradeStartId).HasComment("職等(起)");
            entity.Property(e => e.JobTitleNameEn)
                .HasMaxLength(50)
                .HasComment("職稱英文名稱")
                .HasColumnName("JobTitleNameEN");
            entity.Property(e => e.Memo).HasComment("備註");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職稱名稱");
            entity.Property(e => e.TrialEvaluationType).HasComment("評核類別(10=一般人員/20=主管)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.JobTitles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobTitle_Company");

            entity.HasOne(d => d.GradeEnd).WithMany(p => p.JobTitleGradeEnds)
                .HasForeignKey(d => d.GradeEndId)
                .HasConstraintName("FK_JobTitle_GradeEnd");

            entity.HasOne(d => d.GradeStart).WithMany(p => p.JobTitleGradeStarts)
                .HasForeignKey(d => d.GradeStartId)
                .HasConstraintName("FK_JobTitle_GradeStart");

            entity.HasOne(d => d.TrialEvaluationSet).WithMany(p => p.JobTitles)
                .HasForeignKey(d => new { d.TrialEvaluationType, d.CompanyId })
                .HasConstraintName("FK_JobTitle_TrialEvaluationSet");
        });

        modelBuilder.Entity<JobType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JOB_TYPE");

            entity.ToTable("JobType");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_JobType").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職務類別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職務類別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.JobTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobType_Company");
        });

        modelBuilder.Entity<KnowledgeSkill>(entity =>
        {
            entity.ToTable("KnowledgeSkill");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_KnowledgeSkill").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("知識技能代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Memo).HasComment("描述");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("知識技能名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.KnowledgeSkills)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KnowledgeSkill_Company");
        });

        modelBuilder.Entity<LaborCompare>(entity =>
        {
            entity.ToTable("LaborCompare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckCode)
                .HasMaxLength(1)
                .HasComment("檢查碼                   ");
            entity.Property(e => e.CheckFlag)
                .HasMaxLength(1)
                .HasComment("檢查註記");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.CompanyMoney).HasComment("公司負擔");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasComment("員工姓名");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.InsureYearMonth)
                .HasMaxLength(6)
                .HasComment("保險年月");
            entity.Property(e => e.LaborDate)
                .HasComment("勞保投保日")
                .HasColumnType("datetime");
            entity.Property(e => e.LaborNo)
                .HasMaxLength(30)
                .HasComment("勞保投保單位代碼");
            entity.Property(e => e.PersonalMoney).HasComment("個人負擔");
            entity.Property(e => e.SpecialCode)
                .HasMaxLength(1)
                .HasComment("特殊碼");

            entity.HasOne(d => d.Company).WithMany(p => p.LaborCompares)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LaborCompare_Company");
        });

        modelBuilder.Entity<LaborInsure>(entity =>
        {
            entity.ToTable("LaborInsure");

            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Insure).HasComment("投保金額");
            entity.Property(e => e.LaborInsureNo)
                .HasMaxLength(2)
                .HasComment("勞保級距");
            entity.Property(e => e.SalaryMax).HasComment("薪資上限");
            entity.Property(e => e.SalaryMin).HasComment("薪資下限");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.LaborInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LaborInsure_Company");
        });

        modelBuilder.Entity<LaborInsureDay>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.LaborInsureId, e.CountDays });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LaborInsureId).HasColumnName("LaborInsure_ID");
        });

        modelBuilder.Entity<LaborRate>(entity =>
        {
            entity.ToTable("LaborRate");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.MinimumWage).HasComment("每月最低薪資");
            entity.Property(e => e.OnlyHurtEmp).HasComment("只適用職業災害保險-職業災害保險員工負擔比例");
            entity.Property(e => e.OnlyHurtGover).HasComment("只適用職業災害保險-職業災害保險政府負擔比例");
            entity.Property(e => e.OnlyHurtHirer).HasComment("只適用職業災害保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.OnlyHurtRate).HasComment("只適用職業災害保險-職業災害保險費率");
            entity.Property(e => e.PaySalEmp).HasComment("積欠工資墊償員工負擔比例");
            entity.Property(e => e.PaySalGover).HasComment("積欠工資墊償政府負擔比例");
            entity.Property(e => e.PaySalHirer).HasComment("積欠工資墊償雇主負擔比例");
            entity.Property(e => e.PaySalRate).HasComment("積欠工資墊償費率");
            entity.Property(e => e.SuitGeneralEmp).HasComment("適用就業保險-普通事故保險費員工負擔比例");
            entity.Property(e => e.SuitGeneralGover).HasComment("適用就業保險-普通事故保險費政府負擔比例");
            entity.Property(e => e.SuitGeneralHirer).HasComment("適用就業保險-普通事故保險費雇主負擔比例");
            entity.Property(e => e.SuitGeneralRate).HasComment("適用就業保險-普通事故保險費費率");
            entity.Property(e => e.SuitHurtEmp).HasComment("適用就業保險-職業災害保險員工負擔比例");
            entity.Property(e => e.SuitHurtGover).HasComment("適用就業保險-職業災害保險政府負擔比例");
            entity.Property(e => e.SuitHurtHirer).HasComment("適用就業保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.SuitHurtMax).HasComment("職災最高投保薪資");
            entity.Property(e => e.SuitHurtRate).HasComment("適用就業保險-職業災害保險費率");
            entity.Property(e => e.SuitJobEmp).HasComment("適用就業保險-就業保險費員工負擔比例");
            entity.Property(e => e.SuitJobGover).HasComment("適用就業保險-就業保險費政府負擔比例");
            entity.Property(e => e.SuitJobHirer).HasComment("適用就業保險-就業保險費雇主負擔比例");
            entity.Property(e => e.SuitJobRate).HasComment("適用就業保險-就業保險費費率");
            entity.Property(e => e.UnSuitGeneralEmp).HasComment("不適用就業保險-普通事故保險費員工負擔比例");
            entity.Property(e => e.UnSuitGeneralGover).HasComment("不適用就業保險-普通事故保險費政府負擔比例");
            entity.Property(e => e.UnSuitGeneralHirer).HasComment("不適用就業保險-普通事故保險費雇主負擔比例");
            entity.Property(e => e.UnSuitGeneralRate).HasComment("不適用就業保險-普通事故保險費費率");
            entity.Property(e => e.UnSuitHurtEmp).HasComment("不適用就業保險-職業災害保險員工負擔比例");
            entity.Property(e => e.UnSuitHurtGover).HasComment("不適用就業保險-職業災害保險政府負擔比例");
            entity.Property(e => e.UnSuitHurtHirer).HasComment("不適用就業保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.UnSuitHurtRate).HasComment("不適用就業保險-職業災害保險費率");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.LaborRates)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_LaborRate_Company");
        });

        modelBuilder.Entity<LaborRateWork>(entity =>
        {
            entity.ToTable("LaborRateWork");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("失效日");
            entity.Property(e => e.MinimumWage).HasComment("每月最低薪資");
            entity.Property(e => e.OnlyHurtEmp).HasComment("只適用職業災害保險-職業災害保險員工負擔比例");
            entity.Property(e => e.OnlyHurtGover).HasComment("只適用職業災害保險-職業災害保險政府負擔比例");
            entity.Property(e => e.OnlyHurtHirer).HasComment("只適用職業災害保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.OnlyHurtRate).HasComment("只適用職業災害保險-職業災害保險費率");
            entity.Property(e => e.PaySalEmp).HasComment("積欠工資墊償員工負擔比例");
            entity.Property(e => e.PaySalGover).HasComment("積欠工資墊償政府負擔比例");
            entity.Property(e => e.PaySalHirer).HasComment("積欠工資墊償雇主負擔比例");
            entity.Property(e => e.PaySalRate).HasComment("積欠工資墊償費率");
            entity.Property(e => e.SuitGeneralEmp).HasComment("適用就業保險-普通事故保險費員工負擔比例");
            entity.Property(e => e.SuitGeneralGover).HasComment("適用就業保險-普通事故保險費政府負擔比例");
            entity.Property(e => e.SuitGeneralHirer).HasComment("適用就業保險-普通事故保險費雇主負擔比例");
            entity.Property(e => e.SuitGeneralRate).HasComment("適用就業保險-普通事故保險費費率");
            entity.Property(e => e.SuitHurtEmp).HasComment("適用就業保險-職業災害保險員工負擔比例");
            entity.Property(e => e.SuitHurtGover).HasComment("適用就業保險-職業災害保險政府負擔比例");
            entity.Property(e => e.SuitHurtHirer).HasComment("適用就業保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.SuitHurtMax).HasComment("職災最高投保薪資");
            entity.Property(e => e.SuitHurtRate).HasComment("適用就業保險-職業災害保險費率");
            entity.Property(e => e.SuitJobEmp).HasComment("適用就業保險-就業保險費員工負擔比例");
            entity.Property(e => e.SuitJobGover).HasComment("適用就業保險-就業保險費政府負擔比例");
            entity.Property(e => e.SuitJobHirer).HasComment("適用就業保險-就業保險費雇主負擔比例");
            entity.Property(e => e.SuitJobRate).HasComment("適用就業保險-就業保險費費率");
            entity.Property(e => e.UnSuitGeneralEmp).HasComment("不適用就業保險-普通事故保險費員工負擔比例");
            entity.Property(e => e.UnSuitGeneralGover).HasComment("不適用就業保險-普通事故保險費政府負擔比例");
            entity.Property(e => e.UnSuitGeneralHirer).HasComment("不適用就業保險-普通事故保險費雇主負擔比例");
            entity.Property(e => e.UnSuitGeneralRate).HasComment("不適用就業保險-普通事故保險費費率");
            entity.Property(e => e.UnSuitHurtEmp).HasComment("不適用就業保險-職業災害保險員工負擔比例");
            entity.Property(e => e.UnSuitHurtGover).HasComment("不適用就業保險-職業災害保險政府負擔比例");
            entity.Property(e => e.UnSuitHurtHirer).HasComment("不適用就業保險-職業災害保險雇主負擔比例");
            entity.Property(e => e.UnSuitHurtRate).HasComment("不適用就業保險-職業災害保險費率");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
        });

        modelBuilder.Entity<Lang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LANG");

            entity.ToTable("Lang");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Lang").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("語文能力代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("語文能力名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Langs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lang_Company");
        });

        modelBuilder.Entity<LangCertificate>(entity =>
        {
            entity.ToTable("LangCertificate");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_LangCertificate").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'代碼')")
                .HasComment("語言證照代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.LangCertificateGroupId).HasComment("語言證照類別識別碼");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'獎懲名稱')")
                .HasComment("語言證照名稱");
            entity.Property(e => e.PmScore)
                .HasComment("計分(-99.99~99.99)")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.LangCertificates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LangCertificate_Company");

            entity.HasOne(d => d.LangCertificateGroup).WithMany(p => p.LangCertificates)
                .HasForeignKey(d => d.LangCertificateGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LangCertificate_LangCertificateGroup");
        });

        modelBuilder.Entity<LangCertificateGroup>(entity =>
        {
            entity.ToTable("LangCertificateGroup");

            entity.HasIndex(e => new { e.CompanyId, e.Code }, "UX_LangCertificateGroup").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'代碼')")
                .HasComment("語言證照類別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValueSql("(N'獎懲名稱')")
                .HasComment("語言證照類別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");
        });

        modelBuilder.Entity<LeaveReward>(entity =>
        {
            entity.ToTable("LeaveReward");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("核定幣別")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeferredTerm).HasComment("遞延期限(月)");
            entity.Property(e => e.LeaveBeginDate)
                .HasComment("特休到期日(起)")
                .HasColumnType("datetime");
            entity.Property(e => e.LeaveEndDate)
                .HasComment("特休到期日(迄)")
                .HasColumnType("datetime");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.PayDate)
                .HasComment("例外薪資轉入日")
                .HasColumnType("datetime");
            entity.Property(e => e.RewardRate).HasComment("轉代金倍率(來自參數檔)");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("薪資批號");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼((來自參數檔)")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.LeaveRewardCheckCurrencies)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveReward_Currency");

            entity.HasOne(d => d.Company).WithMany(p => p.LeaveRewards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveReward_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.LeaveRewardCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveReward_User");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.LeaveRewardPayCurrencies)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveReward_Currency1");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.LeaveRewards)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveReward_SalaryItem");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.LeaveRewardUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_LeaveReward_User1");
        });

        modelBuilder.Entity<LeaveRewardDetail>(entity =>
        {
            entity.ToTable("LeaveRewardDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CanUseCountTrans)
                .HasComment("可轉代金時數")
                .HasColumnName("CanUseCount_Trans");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Deferred).HasComment("1:遞延 0:轉代金");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpHolidayId)
                .HasComment("原補休核假檔ID")
                .HasColumnName("EmpHoliday_ID");
            entity.Property(e => e.HourlyWage).HasComment("時薪");
            entity.Property(e => e.LeaveRewardId)
                .HasComment("特休轉遞延主檔代碼")
                .HasColumnName("LeaveReward_ID");
            entity.Property(e => e.Reward).HasComment("轉代金金額");
            entity.Property(e => e.Status).HasComment("是否已轉代金或遞延");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");
            entity.Property(e => e.UsedCountCal)
                .HasComment("計算後已用數")
                .HasColumnName("UsedCount_Cal");
            entity.Property(e => e.UsedCountOrg)
                .HasComment("核定已用數")
                .HasColumnName("UsedCount_Org");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.LeaveRewardDetailCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRewardDetail_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.LeaveRewardDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRewardDetail_EmpData");

            entity.HasOne(d => d.EmpHoliday).WithMany(p => p.LeaveRewardDetails)
                .HasForeignKey(d => d.EmpHolidayId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRewardDetail_EmpHoliday");

            entity.HasOne(d => d.LeaveReward).WithMany(p => p.LeaveRewardDetails)
                .HasForeignKey(d => d.LeaveRewardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRewardDetail_LeaveReward");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.LeaveRewardDetailUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_LeaveRewardDetail_User1");
        });

        modelBuilder.Entity<LicenseType>(entity =>
        {
            entity.ToTable("LicenseType");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_LicenseType").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("證照種類代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("證照種類名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.LicenseTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LicenseType_Company");
        });

        modelBuilder.Entity<LogTrigger>(entity =>
        {
            entity.ToTable("Log_Trigger");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Dbname)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("dbname");
            entity.Property(e => e.Istype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("istype");
            entity.Property(e => e.Recoder)
                .HasColumnType("xml")
                .HasColumnName("recoder");
            entity.Property(e => e.Updatedate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updatedate");
        });

        modelBuilder.Entity<Military>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MILITARY");

            entity.ToTable("Military");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Military").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("服役別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("服役別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Militaries)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Military_Company");
        });

        modelBuilder.Entity<Nation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NATION");

            entity.ToTable("Nation");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Nation").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(3)
                .HasComment("國籍代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("國籍名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Nations)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Nation_Company");
        });

        modelBuilder.Entity<NotificationEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NotificationEMail_1");

            entity.ToTable("NotificationEMail");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Email通知代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("Email通知名稱");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.NotificationEmails)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificationEMail_Company");
        });

        modelBuilder.Entity<NotificationEmailRecipient>(entity =>
        {
            entity.ToTable("NotificationEMailRecipient");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期時間")
                .HasColumnType("datetime");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .HasComment("收件者Email");
            entity.Property(e => e.EmpDataId).HasComment("員工資料Id");
            entity.Property(e => e.IsEmployee).HasComment("是否為員工");
            entity.Property(e => e.NotificationEmailId)
                .HasComment("EMail通知資料Id")
                .HasColumnName("NotificationEMailId");
            entity.Property(e => e.Recipient)
                .HasMaxLength(50)
                .HasComment("收件者");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");

            entity.HasOne(d => d.EmpData).WithMany(p => p.NotificationEmailRecipients)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_NotificationEMailRecipient_EmpData");

            entity.HasOne(d => d.NotificationEmail).WithMany(p => p.NotificationEmailRecipients)
                .HasForeignKey(d => d.NotificationEmailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificationEMailRecipient_NotificationEMail");
        });

        modelBuilder.Entity<Overtime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_OVERTIME");

            entity.ToTable("Overtime");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("加班原因");

            entity.HasOne(d => d.Company).WithMany(p => p.Overtimes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Overtime_Company");
        });

        modelBuilder.Entity<Parameter>(entity =>
        {
            entity.ToTable("Parameter");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.Amount).HasComment("參數值");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.Memo)
                .HasMaxLength(200)
                .HasComment("描述");
            entity.Property(e => e.OpenPermissions).HasComment("權限開放");
            entity.Property(e => e.ParameterCode)
                .HasMaxLength(50)
                .HasComment("參數代碼");
            entity.Property(e => e.ParameterGroupCode)
                .HasMaxLength(50)
                .HasComment("參數群組代碼");
            entity.Property(e => e.ParameterGroupName)
                .HasMaxLength(50)
                .HasComment("參數群組名稱");
            entity.Property(e => e.ParameterModule)
                .HasMaxLength(50)
                .HasComment("參數模組");
            entity.Property(e => e.ParameterName)
                .HasMaxLength(50)
                .HasComment("參數名稱");
            entity.Property(e => e.Unit)
                .HasMaxLength(4)
                .HasComment("單位");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
        });

        modelBuilder.Entity<Parameter1>(entity =>
        {
            entity.ToTable("Parameters");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(1)
                .HasComment("參數代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("參數名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Parameter1s)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parameters_Company");
        });

        modelBuilder.Entity<ParametersDetail>(entity =>
        {
            entity.ToTable("ParametersDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FlexField)
                .HasMaxLength(20)
                .HasComment("參數值欄位名稱");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("參數名稱");
            entity.Property(e => e.ParametersDetailOrder).HasComment("順序");
            entity.Property(e => e.ParametersId)
                .HasComment("參數集主檔代碼")
                .HasColumnName("Parameters_ID");

            entity.HasOne(d => d.Parameters).WithMany(p => p.ParametersDetails)
                .HasForeignKey(d => d.ParametersId)
                .HasConstraintName("FK_ParametersDetail_Parameters");
        });

        modelBuilder.Entity<ParametersFlex>(entity =>
        {
            entity.ToTable("ParametersFlex");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Date01).HasColumnType("datetime");
            entity.Property(e => e.Date02).HasColumnType("datetime");
            entity.Property(e => e.Date03).HasColumnType("datetime");
            entity.Property(e => e.Date04).HasColumnType("datetime");
            entity.Property(e => e.Date05).HasColumnType("datetime");
            entity.Property(e => e.Date06).HasColumnType("datetime");
            entity.Property(e => e.Date07).HasColumnType("datetime");
            entity.Property(e => e.Date08).HasColumnType("datetime");
            entity.Property(e => e.Date09).HasColumnType("datetime");
            entity.Property(e => e.Date10).HasColumnType("datetime");
            entity.Property(e => e.ParametersId)
                .HasComment("參數集主檔代碼")
                .HasColumnName("Parameters_ID");
            entity.Property(e => e.Segment01).HasMaxLength(255);
            entity.Property(e => e.Segment02).HasMaxLength(255);
            entity.Property(e => e.Segment03).HasMaxLength(255);
            entity.Property(e => e.Segment04).HasMaxLength(255);
            entity.Property(e => e.Segment05).HasMaxLength(255);
            entity.Property(e => e.Segment06).HasMaxLength(255);
            entity.Property(e => e.Segment07).HasMaxLength(255);
            entity.Property(e => e.Segment08).HasMaxLength(255);
            entity.Property(e => e.Segment09).HasMaxLength(255);
            entity.Property(e => e.Segment10).HasMaxLength(255);
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.ParametersFlexCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParametersFlex_User");

            entity.HasOne(d => d.Parameters).WithMany(p => p.ParametersFlexes)
                .HasForeignKey(d => d.ParametersId)
                .HasConstraintName("FK_ParametersFlex_Parameters");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.ParametersFlexUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_ParametersFlex_User1");
        });

        modelBuilder.Entity<PayCalculateLog>(entity =>
        {
            entity.ToTable("PayCalculateLog");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.CalculateType)
                .HasMaxLength(15)
                .HasComment("計薪類別");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.ExeEndDate)
                .HasComment("計薪結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.ExeStartDate)
                .HasComment("計薪開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Flag).HasMaxLength(1);
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("計薪單號");

            entity.HasOne(d => d.Company).WithMany(p => p.PayCalculateLogs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayCalculateLog_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.PayCalculateLogs)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayCalculateLog_User");
        });

        modelBuilder.Entity<PayCycle>(entity =>
        {
            entity.ToTable("PayCycle");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyInsFlag).HasComment("計算公司保費負擔");
            entity.Property(e => e.CountBeginDate)
                .HasComment("計薪日期(起)")
                .HasColumnType("datetime");
            entity.Property(e => e.CountEndDate)
                .HasComment("計薪日期(迄)")
                .HasColumnType("datetime");
            entity.Property(e => e.DutyBeginDate)
                .HasComment("出勤日期(起)")
                .HasColumnType("datetime");
            entity.Property(e => e.DutyEndDate)
                .HasComment("出勤日期(迄)")
                .HasColumnType("datetime");
            entity.Property(e => e.ExchangeRateDate)
                .HasComment("匯率代碼")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag)
                .HasMaxLength(1)
                .HasComment("鎖定註記");
            entity.Property(e => e.OverBeginDate)
                .HasComment("加班日期(起)")
                .HasColumnType("datetime");
            entity.Property(e => e.OverEndDate)
                .HasComment("加班日期(迄)")
                .HasColumnType("datetime");
            entity.Property(e => e.PayDate)
                .HasComment("給付日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.PayCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayCycle_Company");
        });

        modelBuilder.Entity<PayItem>(entity =>
        {
            entity.ToTable("PayItem");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentBase).HasComment("請假基礎");
            entity.Property(e => e.CalFormula)
                .HasMaxLength(1000)
                .HasComment("計算公式");
            entity.Property(e => e.Code)
                .HasMaxLength(7)
                .HasComment("薪資項目代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.Formula)
                .HasMaxLength(100)
                .HasComment("公式");
            entity.Property(e => e.HealthAddBase).HasComment("健保補充保費基礎");
            entity.Property(e => e.HealthBase).HasComment("健保基礎");
            entity.Property(e => e.LaborBase).HasComment("勞保基礎");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("薪資項目名稱");
            entity.Property(e => e.Operator)
                .HasMaxLength(1)
                .HasComment("加減項");
            entity.Property(e => e.OvertimeBase).HasComment("加班基礎");
            entity.Property(e => e.PayAmount).HasComment("給付金額");
            entity.Property(e => e.PayWay)
                .HasMaxLength(1)
                .HasComment("給付方式");
            entity.Property(e => e.ReportType)
                .HasMaxLength(1)
                .HasComment("經濟部報表歸屬(y:經常性/n:非經常性/o:加班費/e:非薪資)");
            entity.Property(e => e.RetireBase).HasComment("退休金基礎");
            entity.Property(e => e.SalaryBase).HasComment("薪資基礎");
            entity.Property(e => e.SalaryItemCycle)
                .HasMaxLength(2)
                .HasComment("週期");
            entity.Property(e => e.SalaryItemGroupId)
                .HasComment("薪資項目群組")
                .HasColumnName("SalaryItemGroup_ID");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.SalaryItemType)
                .HasMaxLength(6)
                .HasComment("薪資項目類別");
            entity.Property(e => e.Scale).HasComment("計算小數位數");
            entity.Property(e => e.TaxRate).HasComment("扣繳率");
            entity.Property(e => e.WelfareBase).HasComment("福利金基礎");
            entity.Property(e => e.YearBase).HasComment("年終獎金基礎");

            entity.HasOne(d => d.Company).WithMany(p => p.PayItems)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayItem_Company");

            entity.HasOne(d => d.SalaryItemGroup).WithMany(p => p.PayItems)
                .HasForeignKey(d => d.SalaryItemGroupId)
                .HasConstraintName("FK_PayItem_SalaryItemGroup");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.PayItems)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayItem_SalaryItem");
        });

        modelBuilder.Entity<PayNoPay>(entity =>
        {
            entity.ToTable("PayNoPay");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("發薪批號");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別代碼")
                .HasColumnName("SalaryType_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.PayNoPays)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayNoPay_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.PayNoPays)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayNoPay_EmpData");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.PayNoPays)
                .HasForeignKey(d => d.SalaryTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayNoPay_SalaryType");
        });

        modelBuilder.Entity<PerfectAttCycle>(entity =>
        {
            entity.ToTable("PerfectAttCycle");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnName("ID");
            entity.Property(e => e.AbsentFlag).HasComment("請假flag");
            entity.Property(e => e.AbsentNumber)
                .HasComment("請假時數")
                .HasColumnType("decimal(6, 2)");
            entity.Property(e => e.AttendanceAmt)
                .HasComment("全勤獎金")
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.AttendanceBegin)
                .HasComment("計算日期起")
                .HasColumnType("datetime");
            entity.Property(e => e.AttendanceEnd)
                .HasComment("計算日期迄")
                .HasColumnType("datetime");
            entity.Property(e => e.Awlflag)
                .HasComment("曠職flag")
                .HasColumnName("AWLFlag");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CountDate)
                .HasComment("計算時間")
                .HasColumnType("datetime");
            entity.Property(e => e.CountFlag).HasComment("計算flag");
            entity.Property(e => e.CountMsg)
                .HasMaxLength(100)
                .HasComment("計算結果");
            entity.Property(e => e.CurrencyId)
                .HasComment("幣別代碼")
                .HasColumnName("Currency_ID");
            entity.Property(e => e.DutyCardFlag).HasComment("缺卡次數flag");
            entity.Property(e => e.DutyCardNumber)
                .HasComment("缺卡次數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.EsscardFlag)
                .HasComment("補卡次數flag")
                .HasColumnName("ESSCardFlag");
            entity.Property(e => e.EsscardNumber)
                .HasComment("補卡次數")
                .HasColumnType("decimal(4, 0)")
                .HasColumnName("ESSCardNumber");
            entity.Property(e => e.LateFlag).HasComment("遲到次數flag");
            entity.Property(e => e.LateNumber)
                .HasComment("遲到次數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.LateTimeFlag).HasComment("遲到分鐘數flag");
            entity.Property(e => e.LateTimeNumber)
                .HasComment("遲到分鐘數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.PayDate)
                .HasComment("例外薪資日期")
                .HasColumnType("datetime");
            entity.Property(e => e.PayFormNo)
                .HasMaxLength(15)
                .HasComment("單號");
            entity.Property(e => e.PayYm)
                .HasMaxLength(7)
                .HasComment("獎金年月(yyyy/mm)")
                .HasColumnName("PayYM");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.PerfectAttCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfectAttCycle_Company");

            entity.HasOne(d => d.Currency).WithMany(p => p.PerfectAttCycles)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfectAttCycle_Currency");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.PerfectAttCycles)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfectAttCycle_SalaryItem");
        });

        modelBuilder.Entity<PerfectAttDetail>(entity =>
        {
            entity.ToTable("PerfectAttDetail");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnName("ID");
            entity.Property(e => e.AbsentNumber)
                .HasComment("請假時數")
                .HasColumnType("decimal(6, 2)");
            entity.Property(e => e.Awlnumber)
                .HasComment("曠職時數")
                .HasColumnType("decimal(4, 0)")
                .HasColumnName("AWLNumber");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DutyCardNumber)
                .HasComment("缺卡次數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EsscardNumber)
                .HasComment("補卡次數")
                .HasColumnType("decimal(4, 0)")
                .HasColumnName("ESSCardNumber");
            entity.Property(e => e.LateNumber)
                .HasComment("遲到次數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.LateTimeNumber)
                .HasComment("遲到分鐘數")
                .HasColumnType("decimal(4, 0)");
            entity.Property(e => e.PerfectAttAmt)
                .HasComment("全勤獎金")
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PerfectAttId)
                .HasComment("全勤獎金ID")
                .HasColumnName("PerfectAtt_ID");
            entity.Property(e => e.PerfectAttOrg)
                .HasComment("原全勤獎金")
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ReWardStatus)
                .HasMaxLength(1)
                .HasComment("狀態(null:試算階段  y:已轉入例外薪資)");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.EmpData).WithMany(p => p.PerfectAttDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfectAttDetail_EmpData");

            entity.HasOne(d => d.PerfectAtt).WithMany(p => p.PerfectAttDetails)
                .HasForeignKey(d => d.PerfectAttId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfectAttDetail_PerfectAttCycle");
        });

        modelBuilder.Entity<PfScale>(entity =>
        {
            entity.ToTable("PfScale");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_PfScale").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("考核等級代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("考核等級名稱");
            entity.Property(e => e.PmScore)
                .HasComment("計分(-99.99~99.99)")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.PfScales)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PfScale_Company");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_POSITION");

            entity.ToTable("Position");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Position").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("職級代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("職級名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Positions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Position_Company");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Project");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別ID")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Enabled).HasComment("啟用與否");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.ProjectEmpDataId)
                .HasComment("專案負責人")
                .HasColumnName("ProjectEmpData_ID");
            entity.Property(e => e.Remark).HasComment("備註");

            entity.HasOne(d => d.Company).WithMany(p => p.Projects)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_Company");

            entity.HasOne(d => d.ProjectEmpData).WithMany(p => p.Projects)
                .HasForeignKey(d => d.ProjectEmpDataId)
                .HasConstraintName("FK_Project_EmpData");
        });

        modelBuilder.Entity<ProjectExperience>(entity =>
        {
            entity.ToTable("ProjectExperience");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DurationEnd)
                .HasMaxLength(7)
                .HasComment("專案期程迄");
            entity.Property(e => e.DurationStart)
                .HasMaxLength(7)
                .HasComment("專案期程起");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼ID")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EnvironmentTools)
                .HasMaxLength(500)
                .HasComment("作業環境及工具");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .HasComment("專案名稱");
            entity.Property(e => e.ProjectNumber).HasComment("專案人數");
            entity.Property(e => e.ProjectOverview)
                .HasMaxLength(500)
                .HasComment("專案概述");
            entity.Property(e => e.ProjectRole)
                .HasMaxLength(100)
                .HasComment("專案角色");
            entity.Property(e => e.UseTechnology)
                .HasMaxLength(500)
                .HasComment("使用技術");

            entity.HasOne(d => d.EmpData).WithMany(p => p.ProjectExperiences)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProjectExperience_EmpData");
        });

        modelBuilder.Entity<PromotionCycle>(entity =>
        {
            entity.ToTable("PromotionCycle");

            entity.HasIndex(e => new { e.PromotionNo, e.CompanyId }, "UX_PromotionCycle").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BaseDate).HasComment("資料基準日期");
            entity.Property(e => e.BeginDate).HasComment("受理時間(起)");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("受理時間(迄)");
            entity.Property(e => e.Highest).HasComment("符合現職職稱最高職等(0=否/1=是)");
            entity.Property(e => e.Memo).HasComment("晉陞辦理依據");
            entity.Property(e => e.PfScaleYear).HasComment("考評等第連續N年");
            entity.Property(e => e.PresentYear).HasComment("任現職N年以上");
            entity.Property(e => e.PromotionNo)
                .HasMaxLength(50)
                .HasComment("晉陞批號");
            entity.Property(e => e.ReplyDate).HasComment("回覆期限");
            entity.Property(e => e.State).HasComment("晉陞狀態(10=批號建立/20=產生名單/30=職缺開立/40=晉陞申請/50=晉陞甄審/60=晉陞通知)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");
            entity.Property(e => e.Year).HasComment("年度");

            entity.HasOne(d => d.Company).WithMany(p => p.PromotionCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionCycle_Company");
        });

        modelBuilder.Entity<PromotionCyclePfScale>(entity =>
        {
            entity.HasKey(e => new { e.PromotionCycleId, e.PfScaleId });

            entity.ToTable("PromotionCyclePfScale");

            entity.Property(e => e.PromotionCycleId).HasComment("晉陞批號設定識別碼");
            entity.Property(e => e.PfScaleId).HasComment("考評等第識別碼");
            entity.Property(e => e.MathKind)
                .HasMaxLength(2)
                .HasComment("數學符號(me=大於等於/m=大於/e=等於/l=小於/le=小於等於)");
            entity.Property(e => e.PfScaleAmount).HasComment("考評等第數量");

            entity.HasOne(d => d.PfScale).WithMany(p => p.PromotionCyclePfScales)
                .HasForeignKey(d => d.PfScaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionCyclePfScale_PfScale");

            entity.HasOne(d => d.PromotionCycle).WithMany(p => p.PromotionCyclePfScales)
                .HasForeignKey(d => d.PromotionCycleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionCyclePfScale_PromotionCycle");
        });

        modelBuilder.Entity<PromotionEmp>(entity =>
        {
            entity.ToTable("PromotionEmp");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AwardScore)
                .HasComment("獎懲得分")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.DeptId).HasComment("單位名稱識別碼");
            entity.Property(e => e.EducationScore)
                .HasComment("學歷得分")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EmpDataId).HasComment("員工編號識別碼");
            entity.Property(e => e.GradeId).HasComment("職等識別碼");
            entity.Property(e => e.JobFunctionId).HasComment("職務識別碼");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.LangScore)
                .HasComment("語言能力得分")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Memo).HasComment("備註(晉陞資格=不通過，此欄位必填)");
            entity.Property(e => e.PfScaleScore)
                .HasComment("考核得分")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PositionId).HasComment("職級識別碼");
            entity.Property(e => e.PresentDate).HasComment("任現職日期");
            entity.Property(e => e.PromotionCycleId).HasComment("晉陞批號識別碼");
            entity.Property(e => e.PromotionStatus).HasComment("晉陞資格(0=不通過/1=通過)");
            entity.Property(e => e.TrainingScore)
                .HasComment("訓練進修得分")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");
            entity.Property(e => e.YearScore)
                .HasComment("年資得分")
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Dept).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionEmp_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionEmp_EmpData");

            entity.HasOne(d => d.Grade).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_PromotionEmp_Grade");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_PromotionEmp_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_PromotionEmp_JobTitle");

            entity.HasOne(d => d.Position).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_PromotionEmp_Position");

            entity.HasOne(d => d.PromotionCycle).WithMany(p => p.PromotionEmps)
                .HasForeignKey(d => d.PromotionCycleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionEmp_PromotionCycle");
        });

        modelBuilder.Entity<PromotionLicenseType>(entity =>
        {
            entity.ToTable("PromotionLicenseType");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.LicenseTypeId).HasComment("證照種類識別碼");
            entity.Property(e => e.PromotionCycleId).HasComment("晉陞批號識別碼");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");
            entity.Property(e => e.YearAbove).HasComment("N年以上");

            entity.HasOne(d => d.LicenseType).WithMany(p => p.PromotionLicenseTypes)
                .HasForeignKey(d => d.LicenseTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionLicenseType_LicenseType");

            entity.HasOne(d => d.PromotionCycle).WithMany(p => p.PromotionLicenseTypes)
                .HasForeignKey(d => d.PromotionCycleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionLicenseType_PromotionCycle");
        });

        modelBuilder.Entity<QualificationsDetail>(entity =>
        {
            entity.ToTable("QualificationsDetail");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_QualificationsDetail").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("資格要求代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Memo).HasComment("說明");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("資格要求名稱");
            entity.Property(e => e.QualificationsTypeId).HasComment("資格要求類別識別碼");
            entity.Property(e => e.Sort).HasComment("排序");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.QualificationsDetails)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QualificationsDetail_Company");

            entity.HasOne(d => d.QualificationsType).WithMany(p => p.QualificationsDetails)
                .HasForeignKey(d => d.QualificationsTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QualificationsDetail_QualificationsType");
        });

        modelBuilder.Entity<QualificationsType>(entity =>
        {
            entity.ToTable("QualificationsType");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_QualificationsType").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("類別代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Memo).HasComment("描述");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("類別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.QualificationsTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QualificationsType_Company");
        });

        modelBuilder.Entity<RecruitCareer>(entity =>
        {
            entity.ToTable("RecruitCareer");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CareerBeginYearMonth)
                .HasMaxLength(7)
                .HasComment("起始年月");
            entity.Property(e => e.CareerEndYearMonth)
                .HasMaxLength(7)
                .HasComment("結束年月");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .HasComment("公司名稱");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasComment("部門名稱");
            entity.Property(e => e.IsApprove).HasComment("有效(相關)年資");
            entity.Property(e => e.JobFunction)
                .HasMaxLength(100)
                .HasComment("職務名稱");
            entity.Property(e => e.MonthSalary).HasComment("每月薪資");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");
            entity.Property(e => e.ResignationReason)
                .HasMaxLength(100)
                .HasComment("離職原因");
            entity.Property(e => e.WorkContent).HasComment("工作內容");
            entity.Property(e => e.WorkingYear).HasComment("年資");
        });

        modelBuilder.Entity<RecruitDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址");
            entity.Property(e => e.BeginYearMonth)
                .HasMaxLength(7)
                .HasComment("起始年月");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Degree).HasComment("是否取得學位");
            entity.Property(e => e.DeptDescription)
                .HasMaxLength(100)
                .HasComment("科系名稱");
            entity.Property(e => e.DesiredJob)
                .HasMaxLength(200)
                .HasComment("希望職類");
            entity.Property(e => e.DesiredLocation)
                .HasMaxLength(200)
                .HasComment("希望地點");
            entity.Property(e => e.EditEndDate)
                .HasComment("維護失效時間")
                .HasColumnType("datetime");
            entity.Property(e => e.EditGuid).HasComment("維護通知ID");
            entity.Property(e => e.EducationId)
                .HasComment("教育程度代碼")
                .HasColumnName("Education_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndYearMonth)
                .HasMaxLength(7)
                .HasComment("結束年月");
            entity.Property(e => e.Expertise)
                .HasMaxLength(200)
                .HasComment("其他電腦專長");
            entity.Property(e => e.FollowDate)
                .HasComment("最後面試追蹤日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Health)
                .HasMaxLength(1)
                .HasComment("健康狀況");
            entity.Property(e => e.Height).HasComment("身高");
            entity.Property(e => e.Hometown)
                .HasMaxLength(50)
                .HasComment("籍貫");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.Interest)
                .HasMaxLength(100)
                .HasComment("個人興趣");
            entity.Property(e => e.Introducer)
                .HasMaxLength(50)
                .HasComment("介紹人");
            entity.Property(e => e.IntroducerId)
                .HasComment("介紹人員工代碼")
                .HasColumnName("IntroducerID");
            entity.Property(e => e.IsFollow).HasComment("是否追蹤");
            entity.Property(e => e.JobTypeId)
                .HasComment("職務類別")
                .HasColumnName("JobType_ID");
            entity.Property(e => e.License).HasComment("訓練認證");
            entity.Property(e => e.Married).HasComment("婚姻狀況");
            entity.Property(e => e.Mobile)
                .HasMaxLength(20)
                .HasComment("手機號碼");
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.NationType).HasComment("身分別");
            entity.Property(e => e.NeverHireFlag).HasComment("永不錄用標記");
            entity.Property(e => e.PersonalEmail)
                .HasMaxLength(60)
                .HasComment("個人電子郵件信箱");
            entity.Property(e => e.Personality)
                .HasMaxLength(100)
                .HasComment("人格特質");
            entity.Property(e => e.RecruitDate)
                .HasComment("登錄日期")
                .HasColumnType("datetime");
            entity.Property(e => e.RecruitId)
                .HasMaxLength(50)
                .HasComment("履歷編號")
                .HasColumnName("RecruitID");
            entity.Property(e => e.RecruitJobId)
                .HasComment("招募職缺")
                .HasColumnName("RecruitJob_ID");
            entity.Property(e => e.RecruitName)
                .HasMaxLength(50)
                .HasComment("招募人員姓名");
            entity.Property(e => e.RecruitNameEn)
                .HasMaxLength(50)
                .HasComment("招募人員英文姓名")
                .HasColumnName("RecruitNameEN");
            entity.Property(e => e.RecruitNo)
                .HasMaxLength(50)
                .HasComment("應徵編號");
            entity.Property(e => e.RecruitOperationId)
                .HasComment("應徵管道ID")
                .HasColumnName("RecruitOperation_ID");
            entity.Property(e => e.RecruitStatusId)
                .HasComment("履歷狀態")
                .HasColumnName("RecruitStatus_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.Resume).HasComment("自傳");
            entity.Property(e => e.SchoolDeptId)
                .HasComment("科系類別")
                .HasColumnName("SchoolDept_ID");
            entity.Property(e => e.SchoolName)
                .HasMaxLength(100)
                .HasComment("學校名稱");
            entity.Property(e => e.Seniority).HasComment("有效年資(月)");
            entity.Property(e => e.Sex)
                .HasMaxLength(1)
                .HasComment("性別");
            entity.Property(e => e.Tel)
                .HasMaxLength(20)
                .HasComment("電話號碼");
            entity.Property(e => e.Weight).HasComment("體重");

            entity.HasOne(d => d.Company).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitData_Company");

            entity.HasOne(d => d.Education).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.EducationId)
                .HasConstraintName("FK_RecruitData_Education");

            entity.HasOne(d => d.EmpData).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_RecruitData_EmpData");

            entity.HasOne(d => d.JobType).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.JobTypeId)
                .HasConstraintName("FK_RecruitData_JobType");

            entity.HasOne(d => d.Nation).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitData_Nation");

            entity.HasOne(d => d.RecruitJob).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.RecruitJobId)
                .HasConstraintName("FK_RecruitData_RecruitJob");

            entity.HasOne(d => d.RecruitOperation).WithMany(p => p.RecruitDatumRecruitOperations)
                .HasForeignKey(d => d.RecruitOperationId)
                .HasConstraintName("FK_RecruitData_ErmOption");

            entity.HasOne(d => d.RecruitStatus).WithMany(p => p.RecruitDatumRecruitStatuses)
                .HasForeignKey(d => d.RecruitStatusId)
                .HasConstraintName("FK_RecruitData_ErmOption1");

            entity.HasOne(d => d.SchoolDept).WithMany(p => p.RecruitData)
                .HasForeignKey(d => d.SchoolDeptId)
                .HasConstraintName("FK_RecruitData_SchoolDept");
        });

        modelBuilder.Entity<RecruitJob>(entity =>
        {
            entity.ToTable("RecruitJob");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AskSeniority).HasComment("要求年資");
            entity.Property(e => e.AskSkill).HasComment("技術條件");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別")
                .HasColumnName("Company_ID");
            entity.Property(e => e.ContractMonth).HasComment("合約月數");
            entity.Property(e => e.CostL).HasComment("客戶預算(起)");
            entity.Property(e => e.CostT).HasComment("客戶預算(迄)");
            entity.Property(e => e.DeliveryObjectId)
                .HasComment("送件對象")
                .HasColumnName("DeliveryObject_ID");
            entity.Property(e => e.DeliveryTypeId)
                .HasComment("送件類別")
                .HasColumnName("DeliveryType_ID");
            entity.Property(e => e.DeliveryWindowId)
                .HasComment("送件窗口")
                .HasColumnName("DeliveryWindow_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.JobTypeId)
                .HasComment("職缺類別")
                .HasColumnName("JobType_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.OtherSkill).HasComment("其他需求條件");
            entity.Property(e => e.PaymentTypeId)
                .HasComment("請款方式")
                .HasColumnName("PaymentType_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.SendClose)
                .HasMaxLength(50)
                .HasComment("預計派駐結束");
            entity.Property(e => e.SendSalary).HasComment("駐點核薪");
            entity.Property(e => e.SendStart)
                .HasMaxLength(50)
                .HasComment("預計報到時間");
            entity.Property(e => e.StatusId)
                .HasComment("招募狀態")
                .HasColumnName("Status_ID");
            entity.Property(e => e.WorkCompany)
                .HasMaxLength(50)
                .HasComment("用人公司");
            entity.Property(e => e.WorkLocation)
                .HasMaxLength(200)
                .HasComment("工作地點");

            entity.HasOne(d => d.Company).WithMany(p => p.RecruitJobs)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_RecruitJob_Company");

            entity.HasOne(d => d.DeliveryObject).WithMany(p => p.RecruitJobs)
                .HasForeignKey(d => d.DeliveryObjectId)
                .HasConstraintName("FK_RecruitJob_DeliveryObject");

            entity.HasOne(d => d.DeliveryType).WithMany(p => p.RecruitJobDeliveryTypes)
                .HasForeignKey(d => d.DeliveryTypeId)
                .HasConstraintName("FK_RecruitJob_ErmOption1");

            entity.HasOne(d => d.DeliveryWindow).WithMany(p => p.RecruitJobs)
                .HasForeignKey(d => d.DeliveryWindowId)
                .HasConstraintName("FK_RecruitJob_DeliveryWindow");

            entity.HasOne(d => d.JobType).WithMany(p => p.RecruitJobs)
                .HasForeignKey(d => d.JobTypeId)
                .HasConstraintName("FK_RecruitJob_JobType");

            entity.HasOne(d => d.PaymentType).WithMany(p => p.RecruitJobPaymentTypes)
                .HasForeignKey(d => d.PaymentTypeId)
                .HasConstraintName("FK_RecruitJob_ErmOption2");

            entity.HasOne(d => d.Status).WithMany(p => p.RecruitJobStatuses)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_RecruitJob_ErmOption");
        });

        modelBuilder.Entity<RecruitLang>(entity =>
        {
            entity.ToTable("RecruitLang");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LangId)
                .HasComment("語文能力代碼")
                .HasColumnName("Lang_ID");
            entity.Property(e => e.Listening)
                .HasMaxLength(1)
                .HasComment("聽");
            entity.Property(e => e.Reading)
                .HasMaxLength(1)
                .HasComment("讀");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");
            entity.Property(e => e.Speaking)
                .HasMaxLength(1)
                .HasComment("說");
            entity.Property(e => e.Writing)
                .HasMaxLength(1)
                .HasComment("寫");

            entity.HasOne(d => d.Lang).WithMany(p => p.RecruitLangs)
                .HasForeignKey(d => d.LangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitLang_Lang");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.RecruitLangs)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitLang_RecruitData");
        });

        modelBuilder.Entity<RecruitProject>(entity =>
        {
            entity.ToTable("RecruitProject");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DurationEnd)
                .HasMaxLength(7)
                .HasComment("專案期程迄");
            entity.Property(e => e.DurationStart)
                .HasMaxLength(7)
                .HasComment("專案期程起");
            entity.Property(e => e.EnvironmentTools)
                .HasMaxLength(500)
                .HasComment("作業環境及工具");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .HasComment("專案名稱");
            entity.Property(e => e.ProjectNumber).HasComment("專案人數");
            entity.Property(e => e.ProjectOverview)
                .HasMaxLength(500)
                .HasComment("專案概述");
            entity.Property(e => e.ProjectRole)
                .HasMaxLength(100)
                .HasComment("專案角色");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");
            entity.Property(e => e.UseTechnology)
                .HasMaxLength(500)
                .HasComment("使用技術");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.RecruitProjects)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitProject_RecruitData");
        });

        modelBuilder.Entity<RecruitSkill>(entity =>
        {
            entity.ToTable("RecruitSkill");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");
            entity.Property(e => e.SkillId)
                .HasComment("專業技能代碼")
                .HasColumnName("Skill_ID");
            entity.Property(e => e.SkillLevelId)
                .HasComment("熟練程度")
                .HasColumnName("SkillLevel_ID");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.RecruitSkills)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitSkill_RecruitData");

            entity.HasOne(d => d.Skill).WithMany(p => p.RecruitSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitSkill_Skill");

            entity.HasOne(d => d.SkillLevel).WithMany(p => p.RecruitSkills)
                .HasForeignKey(d => d.SkillLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitSkill_ErmOption");
        });

        modelBuilder.Entity<RecruitUpload>(entity =>
        {
            entity.ToTable("RecruitUpload");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.FileName)
                .HasMaxLength(20)
                .HasComment("檔案名稱");
            entity.Property(e => e.Href)
                .HasMaxLength(200)
                .HasComment("路徑");
            entity.Property(e => e.RecruitDataId)
                .HasComment("招募人員ID")
                .HasColumnName("RecruitData_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.RecruitUploads)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_RecruitUpload_User");

            entity.HasOne(d => d.RecruitData).WithMany(p => p.RecruitUploads)
                .HasForeignKey(d => d.RecruitDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecruitUpload_RecruitData");
        });

        modelBuilder.Entity<Relative>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_RELATIVES");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Relatives").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("稱謂代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("稱謂名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Relatives)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Relatives_Company");
        });

        modelBuilder.Entity<ReportTemplate>(entity =>
        {
            entity.HasKey(e => e.Code);

            entity.ToTable("ReportTemplate");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.PdfContent).HasComment("內容");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");
        });

        modelBuilder.Entity<RestReward>(entity =>
        {
            entity.ToTable("RestReward");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("弊別代碼")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeferredRate).HasComment("補休轉遞延上限(來自參數檔)");
            entity.Property(e => e.DeferredTerm).HasComment("遞延期限(月)");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.RestBeginDate)
                .HasComment("補休年月(當月1號)")
                .HasColumnType("datetime");
            entity.Property(e => e.RestEndDate)
                .HasComment("補休年月(該月月底)")
                .HasColumnType("datetime");
            entity.Property(e => e.RewardRate).HasComment("補休轉代金倍率(來自參數檔)");
            entity.Property(e => e.SalaryBeginDate)
                .HasComment("計薪年月(當月1號)")
                .HasColumnType("datetime");
            entity.Property(e => e.SalaryEndDate)
                .HasComment("計薪年月(該月月底)")
                .HasColumnType("datetime");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("表單編號(不與PayCycle關聯)");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼((來自參數檔)")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.Status).HasMaxLength(1);
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.RestRewardCheckCurrencies)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestReward_CheckCurrency");

            entity.HasOne(d => d.Company).WithMany(p => p.RestRewards)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestReward_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.RestRewardCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestReward_User");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.RestRewardPayCurrencies)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestReward_PayCurrency");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.RestRewards)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestReward_SalaryItem");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.RestRewardUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_RestReward_User1");
        });

        modelBuilder.Entity<RestRewardDetail>(entity =>
        {
            entity.ToTable("RestRewardDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CanUseCount).HasComment("實核可用數");
            entity.Property(e => e.CanUseCountOrg)
                .HasComment("尚可休時數")
                .HasColumnName("CanUseCount_Org");
            entity.Property(e => e.CanUseCountReserve)
                .HasComment("暫保留可休時數")
                .HasColumnName("CanUseCount_reserve");
            entity.Property(e => e.CanUseCountTrans)
                .HasComment("可轉代金時數")
                .HasColumnName("CanUseCount_Trans");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpHolidayId)
                .HasComment("原補休核假檔ID")
                .HasColumnName("EmpHoliday_ID");
            entity.Property(e => e.EmpOverTimeId)
                .HasComment("原加班單ID")
                .HasColumnName("EmpOverTime_ID");
            entity.Property(e => e.H1).HasComment("加班轉代金時數1 ");
            entity.Property(e => e.H2).HasComment("加班轉代金時數2 ");
            entity.Property(e => e.H3).HasComment("加班轉代金時數3 ");
            entity.Property(e => e.H4).HasComment("加班轉代金時數4 ");
            entity.Property(e => e.H5).HasComment("加班轉代金時數5 ");
            entity.Property(e => e.HourlyWage).HasComment("時薪");
            entity.Property(e => e.Rate1).HasComment("各級加班費率1");
            entity.Property(e => e.Rate2).HasComment("各級加班費率2");
            entity.Property(e => e.Rate3).HasComment("各級加班費率3");
            entity.Property(e => e.Rate4).HasComment("各級加班費率4");
            entity.Property(e => e.Rate5).HasComment("各級加班費率5");
            entity.Property(e => e.ReWardStatus)
                .HasMaxLength(1)
                .HasComment("狀態   null:試算階段  y:已轉入例外薪資");
            entity.Property(e => e.RestRewardId)
                .HasComment("補休轉遞延主檔代碼")
                .HasColumnName("RestReward_ID");
            entity.Property(e => e.RestStatus)
                .HasMaxLength(1)
                .HasComment("狀態   null:試算階段  y:已轉入補休遞延");
            entity.Property(e => e.Reward).HasComment("實際代金金額");
            entity.Property(e => e.RewardOrg)
                .HasComment("原代金金額")
                .HasColumnName("Reward_Org");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.RestRewardDetailCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestRewardDetail_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.RestRewardDetails)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestRewardDetail_EmpData");

            entity.HasOne(d => d.EmpHoliday).WithMany(p => p.RestRewardDetails)
                .HasForeignKey(d => d.EmpHolidayId)
                .HasConstraintName("FK_RestRewardDetail_EmpHoliday");

            entity.HasOne(d => d.EmpOverTime).WithMany(p => p.RestRewardDetails)
                .HasForeignKey(d => d.EmpOverTimeId)
                .HasConstraintName("FK_RestRewardDetail_EmpOvertime");

            entity.HasOne(d => d.RestReward).WithMany(p => p.RestRewardDetails)
                .HasForeignKey(d => d.RestRewardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RestRewardDetail_RestRewardDetail");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.RestRewardDetailUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_RestRewardDetail_User1");
        });

        modelBuilder.Entity<RetireCompare>(entity =>
        {
            entity.ToTable("RetireCompare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChangeContent)
                .HasMaxLength(10)
                .HasComment("異動內容");
            entity.Property(e => e.ChangeMoney).HasComment("異動金額");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(12)
                .HasComment("異動原因");
            entity.Property(e => e.ChangeYearMonth)
                .HasMaxLength(7)
                .HasComment("異動年月        ");
            entity.Property(e => e.CheckCode)
                .HasMaxLength(1)
                .HasComment("檢查碼                   ");
            entity.Property(e => e.CompanyId).HasColumnName("Company_ID");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasComment("員工姓名");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.InsureMoney).HasComment("投保金額");
            entity.Property(e => e.LaborNo)
                .HasMaxLength(30)
                .HasComment("勞保投保單位代碼");
            entity.Property(e => e.Mark1)
                .HasMaxLength(2)
                .HasComment("備註一");
            entity.Property(e => e.Mark2)
                .HasMaxLength(2)
                .HasComment("備註二");
            entity.Property(e => e.PayYearMonth)
                .HasMaxLength(7)
                .HasComment("計費年月");
            entity.Property(e => e.PersonalRate).HasComment("個人提撥率");
            entity.Property(e => e.RetireMoney).HasComment("應繳金額");
            entity.Property(e => e.TransDate)
                .HasMaxLength(7)
                .HasComment("資料異動日期時間");
            entity.Property(e => e.TransMark)
                .HasMaxLength(1)
                .HasComment("異動別");

            entity.HasOne(d => d.Company).WithMany(p => p.RetireCompares)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetireCompare_Company");
        });

        modelBuilder.Entity<RetireInsure>(entity =>
        {
            entity.ToTable("RetireInsure");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.InsureAmount).HasComment("提撥金額");
            entity.Property(e => e.RetireInsureNo)
                .HasMaxLength(2)
                .HasComment("級數");
            entity.Property(e => e.SalaryMax).HasComment("薪資上限");
            entity.Property(e => e.SalaryMin).HasComment("薪資下限");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.RetireInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetireInsure_Company");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.IsDefault).HasComment("是否為預設角色");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Roles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Role_Company");
        });

        modelBuilder.Entity<RoleFunction>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.FunctionId });

            entity.ToTable("RoleFunction");

            entity.Property(e => e.RoleId).HasComment("角色識別碼");
            entity.Property(e => e.FunctionId).HasComment("功能識別碼");
            entity.Property(e => e.CanCreate).HasComment("可否新增");
            entity.Property(e => e.CanDelete).HasComment("可否刪除");
            entity.Property(e => e.CanExport).HasComment("可否匯出");
            entity.Property(e => e.CanRead).HasComment("可否讀取");
            entity.Property(e => e.CanUpdate).HasComment("可否異動");

            entity.HasOne(d => d.Function).WithMany(p => p.RoleFunctions)
                .HasForeignKey(d => d.FunctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleFunction_Function");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleFunctions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleFunction_Role");
        });

        modelBuilder.Entity<SalaryAcct>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CostCenterStdId)
                .HasComment("成本中心代碼")
                .HasColumnName("CostCenterStd_ID");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.Drcr)
                .HasMaxLength(2)
                .HasComment("DR/CR")
                .HasColumnName("DRCR");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(24)
                .HasComment("會計科目")
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glname)
                .HasMaxLength(100)
                .HasComment("會計科目名稱")
                .HasColumnName("GLName");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.Sapassign)
                .HasMaxLength(50)
                .HasColumnName("SAPAssign");
            entity.Property(e => e.Sapcontent)
                .HasMaxLength(50)
                .HasColumnName("SAPContent");
            entity.Property(e => e.Sapscope)
                .HasMaxLength(50)
                .HasComment("業務範圍")
                .HasColumnName("SAPScope");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryAccts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAccts_Company");

            entity.HasOne(d => d.CostCenterStd).WithMany(p => p.SalaryAccts)
                .HasForeignKey(d => d.CostCenterStdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAccts_CostCenterStd");

            entity.HasOne(d => d.Cost).WithMany(p => p.SalaryAccts)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAccts_Cost");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryAccts)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAccts_SalaryItem");
        });

        modelBuilder.Entity<SalaryAcctsGroup>(entity =>
        {
            entity.ToTable("SalaryAcctsGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(1)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Drcr)
                .HasMaxLength(2)
                .HasComment("DR/CR")
                .HasColumnName("DRCR");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(24)
                .HasComment("會計科目")
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glname)
                .HasMaxLength(45)
                .HasComment("會計科目名稱")
                .HasColumnName("GLName");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryAcctsGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsGroup_Company");
        });

        modelBuilder.Entity<SalaryAcctsGroupDetail>(entity =>
        {
            entity.ToTable("SalaryAcctsGroupDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.SalaryAcctsGroupId)
                .HasComment("薪資項目彙總類別主檔代碼")
                .HasColumnName("SalaryAcctsGroup_ID");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.SalaryAcctsGroup).WithMany(p => p.SalaryAcctsGroupDetails)
                .HasForeignKey(d => d.SalaryAcctsGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsGroupDetail_SalaryAcctsGroup");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryAcctsGroupDetails)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsGroupDetail_SalaryItem");
        });

        modelBuilder.Entity<SalaryAcctsPtge>(entity =>
        {
            entity.ToTable("SalaryAcctsPtge");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount).HasComment("金額");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CostCenterStdId)
                .HasComment("成本中心代碼")
                .HasColumnName("CostCenterStd_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.Dlidl)
                .HasComment("DLI/DL")
                .HasColumnName("DLIDL");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("計薪單號");
            entity.Property(e => e.SalaaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaaryItem_ID");
            entity.Property(e => e.SalaryAcctsGroupId)
                .HasComment("薪資項目彙總類別代碼")
                .HasColumnName("SalaryAcctsGroup_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryAcctsPtges)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsPtge_Company");

            entity.HasOne(d => d.CostCenterStd).WithMany(p => p.SalaryAcctsPtges)
                .HasForeignKey(d => d.CostCenterStdId)
                .HasConstraintName("FK_SalaryAcctsPtge_CostCenterStd");

            entity.HasOne(d => d.Dept).WithMany(p => p.SalaryAcctsPtges)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsPtge_Dept");

            entity.HasOne(d => d.SalaaryItem).WithMany(p => p.SalaryAcctsPtges)
                .HasForeignKey(d => d.SalaaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsPtge_SalaryItem");

            entity.HasOne(d => d.SalaryAcctsGroup).WithMany(p => p.SalaryAcctsPtges)
                .HasForeignKey(d => d.SalaryAcctsGroupId)
                .HasConstraintName("FK_SalaryAcctsPtge_SalaryAcctsGroup");
        });

        modelBuilder.Entity<SalaryAcctsTran>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccType)
                .HasMaxLength(1)
                .HasComment("交易類別");
            entity.Property(e => e.Amount).HasComment("數值");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.Drdc)
                .HasMaxLength(2)
                .HasComment("DR/DC")
                .HasColumnName("DRDC");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.Glaccount)
                .HasMaxLength(24)
                .HasComment("會計科目")
                .HasColumnName("GLAccount");
            entity.Property(e => e.Glname)
                .HasMaxLength(45)
                .HasComment("會計科目名稱")
                .HasColumnName("GLName");
            entity.Property(e => e.SalaryAcctsGroupId)
                .HasComment("薪資項目彙總類別主檔代碼")
                .HasColumnName("SalaryAcctsGroup_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryAcctsTrans)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAcctsTrans_Company");

            entity.HasOne(d => d.Cost).WithMany(p => p.SalaryAcctsTrans)
                .HasForeignKey(d => d.CostId)
                .HasConstraintName("FK_SalaryAcctsTrans_Cost");

            entity.HasOne(d => d.Dept).WithMany(p => p.SalaryAcctsTrans)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_SalaryAcctsTrans_Dept");

            entity.HasOne(d => d.SalaryAcctsGroup).WithMany(p => p.SalaryAcctsTrans)
                .HasForeignKey(d => d.SalaryAcctsGroupId)
                .HasConstraintName("FK_SalaryAcctsTrans_SalaryAcctsGroup");
        });

        modelBuilder.Entity<SalaryAllowance>(entity =>
        {
            entity.ToTable("SalaryAllowance");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.GradeId)
                .HasComment("職等代碼")
                .HasColumnName("Grade_ID");
            entity.Property(e => e.JobFunctionId)
                .HasComment("職務代碼")
                .HasColumnName("JobFunction_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.PositionId).HasColumnName("Position_ID");
            entity.Property(e => e.Salary).HasComment("薪資");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.Salarybasis).HasComment("薪點");

            entity.HasOne(d => d.Grade).WithMany(p => p.SalaryAllowances)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_SalaryAllowance_Grade");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.SalaryAllowances)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_SalaryAllowance_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.SalaryAllowances)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_SalaryAllowance_JobTitle");

            entity.HasOne(d => d.Position).WithMany(p => p.SalaryAllowances)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_SalaryAllowance_Position");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryAllowances)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryAllowance_SalaryItem");
        });

        modelBuilder.Entity<SalaryCheck>(entity =>
        {
            entity.ToTable("SalaryCheck");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("核定幣別")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.Salary).HasComment("薪資");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.SalaryCheckCheckCurrencies)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheck_Currency");

            entity.HasOne(d => d.EmpData).WithMany(p => p.SalaryChecks)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheck_EmpData");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.SalaryCheckPayCurrencies)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheck_Currency1");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryChecks)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheck_SalaryItem");
        });

        modelBuilder.Entity<SalaryCheckWork>(entity =>
        {
            entity.ToTable("SalaryCheckWork");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount).HasComment("數值");
            entity.Property(e => e.Balance).HasComment("調整幅度");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("核定幣別")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.Reason).HasComment("原因");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.SalaryCheckWorkCheckCurrencies)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheckWork_Currency");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryCheckWorks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheckWork_Company");

            entity.HasOne(d => d.EmpData).WithMany(p => p.SalaryCheckWorks)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheckWork_EmpData");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.SalaryCheckWorkPayCurrencies)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheckWork_Currency1");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryCheckWorks)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryCheckWork_SalaryItem");
        });

        modelBuilder.Entity<SalaryDatum>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CalFormula).HasComment("計算公式");
            entity.Property(e => e.ClearSalary).HasComment("發薪淨額");
            entity.Property(e => e.CostId)
                .HasComment("費用別代碼")
                .HasColumnName("Cost_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工別代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpTypeId)
                .HasComment("員工別代碼")
                .HasColumnName("EmpType_ID");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.GradeId)
                .HasComment("職等代碼")
                .HasColumnName("Grade_ID");
            entity.Property(e => e.HireId)
                .HasComment("雇用別代碼")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.IncomeTax).HasComment("代扣稅款");
            entity.Property(e => e.JobFunctionId)
                .HasComment("職務代碼")
                .HasColumnName("JobFunction_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.OtherWithholding).HasComment("其他代扣");
            entity.Property(e => e.PositionId)
                .HasComment("職級代碼")
                .HasColumnName("Position_ID");
            entity.Property(e => e.RealDeptId)
                .HasComment("部門代碼")
                .HasColumnName("RealDept_ID");
            entity.Property(e => e.RealSalary).HasComment("實際所得");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別代碼")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasComment("狀態");
            entity.Property(e => e.TaxExemptIncome).HasComment("免稅所得");
            entity.Property(e => e.TaxableIncome).HasComment("應稅所得");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Cost).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.CostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryData_Cost");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.SalaryDatumCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryData_User");

            entity.HasOne(d => d.Dept).WithMany(p => p.SalaryDatumDepts)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryData_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryData_EmpData");

            entity.HasOne(d => d.EmpType).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_SalaryData_EmpType");

            entity.HasOne(d => d.Grade).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_SalaryData_Grade");

            entity.HasOne(d => d.Hire).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.HireId)
                .HasConstraintName("FK_SalaryData_Hire");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_SalaryData_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_SalaryData_JobTitle");

            entity.HasOne(d => d.Position).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_SalaryData_Position");

            entity.HasOne(d => d.RealDept).WithMany(p => p.SalaryDatumRealDepts)
                .HasForeignKey(d => d.RealDeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryData_Dept1");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.SalaryData)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_SalaryData_SalaryType");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.SalaryDatumUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_SalaryData_User1");
        });

        modelBuilder.Entity<SalaryItem>(entity =>
        {
            entity.ToTable("SalaryItem");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentBase).HasComment("請假基礎");
            entity.Property(e => e.CalFormula)
                .HasMaxLength(1000)
                .HasComment("計算公式");
            entity.Property(e => e.Code)
                .HasMaxLength(7)
                .HasComment("薪資項目代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Formula)
                .HasMaxLength(100)
                .HasComment("公式");
            entity.Property(e => e.HealthAddBase).HasComment("健保補充保費基礎");
            entity.Property(e => e.HealthBase).HasComment("健保基礎");
            entity.Property(e => e.LaborBase).HasComment("勞保基礎");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("薪資項目名稱");
            entity.Property(e => e.Operator)
                .HasMaxLength(1)
                .HasComment("加減項");
            entity.Property(e => e.OvertimeBase).HasComment("加班基礎");
            entity.Property(e => e.PayAmount).HasComment("給付金額");
            entity.Property(e => e.PayWay)
                .HasMaxLength(1)
                .HasComment("給付方式");
            entity.Property(e => e.ReportType)
                .HasMaxLength(1)
                .HasComment("經濟部報表歸屬(y:經常性/n:非經常性/o:加班費/e:非薪資)");
            entity.Property(e => e.RetireBase).HasComment("退休金基礎");
            entity.Property(e => e.SalaryItemCycle)
                .HasMaxLength(2)
                .HasComment("週期");
            entity.Property(e => e.SalaryItemGroupId)
                .HasComment("薪資項目群組")
                .HasColumnName("SalaryItemGroup_ID");
            entity.Property(e => e.SalaryItemType)
                .HasMaxLength(6)
                .HasComment("薪資項目類別");
            entity.Property(e => e.Scale).HasComment("計算小數位數");
            entity.Property(e => e.TaxRate).HasComment("扣繳率");
            entity.Property(e => e.WelfareBase).HasComment("福利金基礎");
            entity.Property(e => e.YearBase).HasComment("年終獎金基礎");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryItems)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryItem_Company");

            entity.HasOne(d => d.SalaryItemGroup).WithMany(p => p.SalaryItems)
                .HasForeignKey(d => d.SalaryItemGroupId)
                .HasConstraintName("FK_SalaryItem_SalaryItemGroup");
        });

        modelBuilder.Entity<SalaryItemGroup>(entity =>
        {
            entity.ToTable("SalaryItemGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("薪資項目類別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("薪資項目類別職稱");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryItemGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryItemGroup_Company");
        });

        modelBuilder.Entity<SalaryPay>(entity =>
        {
            entity.ToTable("SalaryPay");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount).HasComment("數值");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CheckCurrencyId)
                .HasComment("核定幣別")
                .HasColumnName("CheckCurrency_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.PayCurrencyId)
                .HasComment("發薪幣別")
                .HasColumnName("PayCurrency_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasComment("備註");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.CheckCurrency).WithMany(p => p.SalaryPayCheckCurrencies)
                .HasForeignKey(d => d.CheckCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_Currency");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryPays)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.SalaryPayCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.SalaryPays)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_EmpData");

            entity.HasOne(d => d.PayCurrency).WithMany(p => p.SalaryPayPayCurrencies)
                .HasForeignKey(d => d.PayCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_Currency1");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryPays)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPay_SalaryItem");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.SalaryPayUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_SalaryPay_User1");
        });

        modelBuilder.Entity<SalaryReverse>(entity =>
        {
            entity.ToTable("SalaryReverse");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FormulaCode).HasMaxLength(50);
            entity.Property(e => e.FormulaName).HasMaxLength(50);
        });

        modelBuilder.Entity<SalaryRole>(entity =>
        {
            entity.ToTable("SalaryRole");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(12)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Flag)
                .HasMaxLength(1)
                .HasComment("標記");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("名稱");
        });

        modelBuilder.Entity<SalaryRoleDetail>(entity =>
        {
            entity.ToTable("SalaryRoleDetail");

            entity.Property(e => e.Id)
                .HasComment("自動流水號(PK)")
                .HasColumnName("ID");
            entity.Property(e => e.SalaryItemId)
                .HasComment("薪資項目代碼")
                .HasColumnName("SalaryItem_ID");
            entity.Property(e => e.SalaryRoleId)
                .HasComment("薪資角色標準代碼")
                .HasColumnName("SalaryRole_ID");

            entity.HasOne(d => d.SalaryItem).WithMany(p => p.SalaryRoleDetails)
                .HasForeignKey(d => d.SalaryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryRoleDetail_SalaryItem");

            entity.HasOne(d => d.SalaryRole).WithMany(p => p.SalaryRoleDetails)
                .HasForeignKey(d => d.SalaryRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryRoleDetail_SalaryRole");
        });

        modelBuilder.Entity<SalaryType>(entity =>
        {
            entity.ToTable("SalaryType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasComment("薪資類別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("薪資類別名稱");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SalaryTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryType_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.SalaryTypeCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryType_User");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.SalaryTypeUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_SalaryType_User1");
        });

        modelBuilder.Entity<SalaryTypeDetail>(entity =>
        {
            entity.ToTable("SalaryTypeDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Condition)
                .HasMaxLength(50)
                .HasComment("條件");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別主檔代碼")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.Value).HasComment("數值");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.SalaryTypeDetails)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_SalaryTypeDetail_SalaryType");
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.ToTable("Schedule");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("班表名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Schedule_Company");
        });

        modelBuilder.Entity<ScheduleChangeLog>(entity =>
        {
            entity.ToTable("ScheduleChangeLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChangeContent)
                .HasMaxLength(200)
                .HasComment("異動內容");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.ScheduleChangeLogs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleChangeLog_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.ScheduleChangeLogs)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleChangeLog_User");
        });

        modelBuilder.Entity<ScheduleSub>(entity =>
        {
            entity.ToTable("ScheduleSub");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassGroupId)
                .HasComment("班別群組代碼")
                .HasColumnName("ClassGroup_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("子班表名稱");
            entity.Property(e => e.ScheduleId)
                .HasComment("班表代碼")
                .HasColumnName("Schedule_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");

            entity.HasOne(d => d.ClassGroup).WithMany(p => p.ScheduleSubs)
                .HasForeignKey(d => d.ClassGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleSub_ClassGroup");

            entity.HasOne(d => d.Schedule).WithMany(p => p.ScheduleSubs)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_ScheduleSub_Schedule");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.ScheduleSubs)
                .HasForeignKey(d => d.WorkCalendarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleSub_WorkCalendar");
        });

        modelBuilder.Entity<ScheduleSubDetail>(entity =>
        {
            entity.ToTable("ScheduleSubDetail");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassGroupId)
                .HasComment("班別群組代碼")
                .HasColumnName("ClassGroup_ID");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ScheduleSubId)
                .HasComment("子班表代碼")
                .HasColumnName("ScheduleSub_ID");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");

            entity.HasOne(d => d.ClassGroup).WithMany(p => p.ScheduleSubDetails)
                .HasForeignKey(d => d.ClassGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleSubDetail_ClassGroup");

            entity.HasOne(d => d.Class).WithMany(p => p.ScheduleSubDetails)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_ScheduleSubDetail_Class");

            entity.HasOne(d => d.ScheduleSub).WithMany(p => p.ScheduleSubDetails)
                .HasForeignKey(d => d.ScheduleSubId)
                .HasConstraintName("FK_ScheduleSubDetail_ScheduleSub");

            entity.HasOne(d => d.Timetable).WithMany(p => p.ScheduleSubDetails)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleSubDetail_Timetable");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.ScheduleSubDetails)
                .HasForeignKey(d => d.WorkCalendarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleSubDetail_WorkCalendar");
        });

        modelBuilder.Entity<ScheduleUploadLog>(entity =>
        {
            entity.ToTable("ScheduleUploadLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.ScheduleUploadDesc).HasComment("班表上傳說明");
            entity.Property(e => e.ScheduleUploadErrorDesc).HasComment("班表上傳錯誤說明");
            entity.Property(e => e.ScheduleYearMonth)
                .HasMaxLength(7)
                .HasComment("班表年月");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.ScheduleUploadLogs)
                .HasForeignKey(d => d.CreateUserId)
                .HasConstraintName("FK_ScheduleUploadLog_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.ScheduleUploadLogs)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_ScheduleUploadLog_EmpData");
        });

        modelBuilder.Entity<SchoolDept>(entity =>
        {
            entity.ToTable("SchoolDept");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_SchoolDept").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("開始日期");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("結束日期");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("科系類別名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.SchoolDepts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SchoolDept_Company");
        });

        modelBuilder.Entity<Sendsm>(entity =>
        {
            entity.HasKey(e => e.Smsid).HasName("PK_SENDSMS_SENDSMS");

            entity.ToTable("SENDSMS");

            entity.Property(e => e.Smsid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SMSID");
            entity.Property(e => e.CorpId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("CORP_ID");
            entity.Property(e => e.DeliverDate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVER_DATE");
            entity.Property(e => e.DrPriority).HasColumnName("DR_PRIORITY");
            entity.Property(e => e.DrStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DR_STATUS");
            entity.Property(e => e.DrStatusCnt).HasColumnName("DR_STATUS_CNT");
            entity.Property(e => e.DrStatusDt)
                .HasColumnType("datetime")
                .HasColumnName("DR_STATUS_DT");
            entity.Property(e => e.Message)
                .HasMaxLength(500)
                .HasDefaultValueSql("('')")
                .HasColumnName("MESSAGE");
            entity.Property(e => e.Messageid)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("MESSAGEID");
            entity.Property(e => e.OrderDate)
                .HasColumnType("datetime")
                .HasColumnName("ORDER_DATE");
            entity.Property(e => e.Prgid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("PRGID");
            entity.Property(e => e.Reask)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('Y')")
                .HasColumnName("REASK");
            entity.Property(e => e.Reno)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("RENO");
            entity.Property(e => e.ResendCnt).HasColumnName("RESEND_CNT");
            entity.Property(e => e.ResendDt)
                .HasColumnType("datetime")
                .HasColumnName("RESEND_DT");
            entity.Property(e => e.Resultcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("RESULTCODE");
            entity.Property(e => e.Resulttext)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("RESULTTEXT");
            entity.Property(e => e.Serial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("SERIAL");
            entity.Property(e => e.SmsType)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("SMS_TYPE");
            entity.Property(e => e.SubmitDate)
                .HasColumnType("datetime")
                .HasColumnName("SUBMIT_DATE");
            entity.Property(e => e.Syscd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("SYSCD");
            entity.Property(e => e.Sysdt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("SYSDT");
            entity.Property(e => e.Target)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("TARGET");
            entity.Property(e => e.Trnsyn)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('N')")
                .HasColumnName("TRNSYN");
            entity.Property(e => e.Userid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("('')")
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<SignParameter>(entity =>
        {
            entity.ToTable("SignParameter");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheckName)
                .HasMaxLength(20)
                .HasComment("參數檢查名稱");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasComment("參數名稱");
            entity.Property(e => e.Value)
                .HasMaxLength(50)
                .HasComment("參數值");

            entity.HasOne(d => d.Company).WithMany(p => p.SignParameters)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SignParameter_Company");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SKILL");

            entity.ToTable("Skill");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("專業技能名稱");
            entity.Property(e => e.SkillGroupId)
                .HasComment("專業技能分類")
                .HasColumnName("SkillGroup_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.Skills)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Skill_Company");

            entity.HasOne(d => d.SkillGroup).WithMany(p => p.Skills)
                .HasForeignKey(d => d.SkillGroupId)
                .HasConstraintName("FK_Skill_SkillGroup");
        });

        modelBuilder.Entity<SkillGroup>(entity =>
        {
            entity.ToTable("SkillGroup");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Sort).HasComment("排序");

            entity.HasOne(d => d.Company).WithMany(p => p.SkillGroups)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SkillGroup_Company");
        });

        modelBuilder.Entity<SocialIdentity>(entity =>
        {
            entity.ToTable("SocialIdentity");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("員工類別名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.SocialIdentities)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialIdentity_Company");
        });

        modelBuilder.Entity<SocialInsure>(entity =>
        {
            entity.ToTable("SocialInsure");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Insure)
                .HasComment("投保金額(For 北京)")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SalaryMax)
                .HasComment("薪資上限(For 北京)")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SalaryMin)
                .HasComment("薪資下限(For 北京)")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SocialInsureNo).HasMaxLength(2);

            entity.HasOne(d => d.Company).WithMany(p => p.SocialInsures)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialInsure_Company");
        });

        modelBuilder.Entity<SocialRate>(entity =>
        {
            entity.ToTable("SocialRate");

            entity.HasIndex(e => new { e.CompanyId, e.SocialTypeId, e.SocialIdentityId }, "UX_SocialRate").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("啟用日")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyAdd)
                .HasComment("公司負擔加計")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyRate)
                .HasComment("公司提撥率")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.EndDate)
                .HasComment("到期日")
                .HasColumnType("datetime");
            entity.Property(e => e.PersonalAdd)
                .HasComment("個人負擔加計")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.PersonalRate)
                .HasComment("個人提撥率")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SalaryAvgMax)
                .HasComment("薪資平均上限")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SalaryAvgMin)
                .HasComment("薪資平均下限")
                .HasColumnType("decimal(15, 4)");
            entity.Property(e => e.SocialIdentityId)
                .HasComment("社保對象ID")
                .HasColumnName("SocialIdentity_ID");
            entity.Property(e => e.SocialTypeId)
                .HasComment("社保險種ID")
                .HasColumnName("SocialType_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SocialRates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialRate_Company");

            entity.HasOne(d => d.SocialIdentity).WithMany(p => p.SocialRates)
                .HasForeignKey(d => d.SocialIdentityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialRate_SocialIdentity");

            entity.HasOne(d => d.SocialType).WithMany(p => p.SocialRates)
                .HasForeignKey(d => d.SocialTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialRate_SocialType");
        });

        modelBuilder.Entity<SocialType>(entity =>
        {
            entity.ToTable("SocialType");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("員工類別名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.SocialTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocialType_Company");
        });

        modelBuilder.Entity<SpecialLeave>(entity =>
        {
            entity.ToTable("SpecialLeave");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AbsentId)
                .HasComment("假別代碼")
                .HasColumnName("Absent_ID");
            entity.Property(e => e.BeginTime)
                .HasComment("開始時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndTime)
                .HasComment("結束時間")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("名稱");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasComment("備註");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");

            entity.HasOne(d => d.Absent).WithMany(p => p.SpecialLeaves)
                .HasForeignKey(d => d.AbsentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SpecialLeave_Absent");

            entity.HasOne(d => d.Company).WithMany(p => p.SpecialLeaves)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SpecialLeave_Company");

            entity.HasOne(d => d.Timetable).WithMany(p => p.SpecialLeaves)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SpecialLeave_Timetable");
        });

        modelBuilder.Entity<SysDataLog>(entity =>
        {
            entity.ToTable("SysDataLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasComment("Action");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Controller)
                .HasMaxLength(50)
                .HasComment("Controller");
            entity.Property(e => e.DataAfter).HasComment("異動後資料");
            entity.Property(e => e.DataBefore).HasComment("異動前資料");
            entity.Property(e => e.ErrorMsg).HasComment("錯誤訊息");
            entity.Property(e => e.LoginIp)
                .HasMaxLength(50)
                .HasComment("使用者IP")
                .HasColumnName("LoginIP");
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .HasComment("資料表名稱");
            entity.Property(e => e.TransDate)
                .HasComment("交易時間")
                .HasColumnType("datetime");
            entity.Property(e => e.TransSuccess).HasComment("交易成功/失敗");
            entity.Property(e => e.TransType)
                .HasMaxLength(1)
                .HasComment("交易類別");
            entity.Property(e => e.UserId)
                .HasComment("使用者代碼")
                .HasColumnName("User_ID");
        });

        modelBuilder.Entity<SysEventLog>(entity =>
        {
            entity.ToTable("SysEventLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasComment("Action");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Controller)
                .HasMaxLength(50)
                .HasComment("Controller");
            entity.Property(e => e.LoginIp)
                .HasMaxLength(50)
                .HasComment("使用者IP")
                .HasColumnName("LoginIP");
            entity.Property(e => e.TransDate)
                .HasComment("交易時間")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasComment("使用者代碼")
                .HasColumnName("User_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SysEventLogs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SysEventLog_Company");

            entity.HasOne(d => d.User).WithMany(p => p.SysEventLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SysEventLog_User");
        });

        modelBuilder.Entity<SysLoginLog>(entity =>
        {
            entity.ToTable("SysLoginLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.LoginIp)
                .HasMaxLength(50)
                .HasComment("使用者IP")
                .HasColumnName("LoginIP");
            entity.Property(e => e.TransDate)
                .HasComment("交易時間")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasComment("使用者代碼")
                .HasColumnName("User_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.SysLoginLogs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SysLoginLog_Company");

            entity.HasOne(d => d.User).WithMany(p => p.SysLoginLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SysLoginLog_User");
        });

        modelBuilder.Entity<SysParameter>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Enabled).HasComment("啟用/停用");
            entity.Property(e => e.LookupCode).HasComment("參數代碼");
            entity.Property(e => e.LookupType)
                .HasMaxLength(100)
                .HasComment("參數類別");
            entity.Property(e => e.ParameterDesc)
                .HasMaxLength(100)
                .HasComment("參數說明");
        });

        modelBuilder.Entity<TaxArea>(entity =>
        {
            entity.ToTable("TaxArea");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CityCode)
                .HasMaxLength(1)
                .HasComment("縣市代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .HasComment("公司名稱");
            entity.Property(e => e.ContactEmail).HasMaxLength(60);
            entity.Property(e => e.ContactPerson).HasMaxLength(50);
            entity.Property(e => e.ContactTel).HasMaxLength(20);
            entity.Property(e => e.DivId)
                .HasMaxLength(2)
                .HasComment("總分處代號")
                .HasColumnName("DivID");
            entity.Property(e => e.FinInsNote).HasMaxLength(50);
            entity.Property(e => e.HousingTaxId)
                .HasMaxLength(12)
                .HasComment("房屋稅籍編號")
                .HasColumnName("HousingTaxID");
            entity.Property(e => e.MediaId)
                .HasMaxLength(4)
                .HasComment("媒體單位代號")
                .HasColumnName("MediaID");
            entity.Property(e => e.OfficeCode)
                .HasMaxLength(2)
                .HasComment("所別");
            entity.Property(e => e.TaxAddress)
                .HasMaxLength(100)
                .HasComment("地址");
            entity.Property(e => e.TaxAuthId)
                .HasMaxLength(3)
                .HasComment("稽徵機關代碼")
                .HasColumnName("TaxAuthID");
            entity.Property(e => e.TaxAuthName)
                .HasMaxLength(100)
                .HasComment("稽徵機關名稱");
            entity.Property(e => e.TaxNo)
                .HasMaxLength(9)
                .HasComment("稅籍編號");
            entity.Property(e => e.UnifiedNo)
                .HasMaxLength(8)
                .HasComment("統一編號");
            entity.Property(e => e.WithholdingAgent)
                .HasMaxLength(30)
                .HasComment("扣繳義務人");

            entity.HasOne(d => d.Company).WithMany(p => p.TaxAreas)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaxArea_Company");
        });

        modelBuilder.Entity<TempAttachment>(entity =>
        {
            entity.ToTable("TempAttachment");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasComment("Guid");
            entity.Property(e => e.AttachmentDate).HasComment("附件上傳時間");
            entity.Property(e => e.AttachmentExtension)
                .HasMaxLength(50)
                .HasComment("附件副檔名");
            entity.Property(e => e.AttachmentFileData).HasComment("附件檔案內容");
            entity.Property(e => e.AttachmentFileName)
                .HasMaxLength(200)
                .HasComment("附件檔案名稱");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
        });

        modelBuilder.Entity<TempEmp>(entity =>
        {
            entity.ToTable("TempEmp");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AssumeDate)
                .HasComment("到職日")
                .HasColumnType("datetime");
            entity.Property(e => e.ClassGroupId)
                .HasComment("班別群組代碼")
                .HasColumnName("ClassGroup_ID");
            entity.Property(e => e.ClassId)
                .HasComment("班別代碼")
                .HasColumnName("Class_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.DeptId)
                .HasComment("部門代碼")
                .HasColumnName("Dept_ID");
            entity.Property(e => e.EatExp).HasComment("Eat Exp");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.EmpTypeId)
                .HasComment("員工別代碼")
                .HasColumnName("EmpType_ID");
            entity.Property(e => e.EndSalary)
                .HasMaxLength(1)
                .HasComment("EndSalary");
            entity.Property(e => e.ExcuteDate)
                .HasComment("執行日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Flag)
                .HasMaxLength(1)
                .HasComment("註記");
            entity.Property(e => e.GradeId)
                .HasComment("職等代碼")
                .HasColumnName("Grade_ID");
            entity.Property(e => e.HireId)
                .HasComment("雇用別代碼")
                .HasColumnName("Hire_ID");
            entity.Property(e => e.JobFunctionId)
                .HasComment("職務代碼")
                .HasColumnName("JobFunction_ID");
            entity.Property(e => e.JobTitleId)
                .HasComment("職稱代碼")
                .HasColumnName("JobTitle_ID");
            entity.Property(e => e.LeaveDate)
                .HasComment("離職日")
                .HasColumnType("datetime");
            entity.Property(e => e.LoadC).HasComment("公司負擔金額");
            entity.Property(e => e.LoadG).HasComment("保額");
            entity.Property(e => e.LoadP).HasComment("個人負擔金額");
            entity.Property(e => e.MemNum).HasComment("眷屬數");
            entity.Property(e => e.Mid)
                .HasMaxLength(15)
                .HasComment("MID")
                .HasColumnName("MID");
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.NtaxHour)
                .HasComment("免稅時數")
                .HasColumnName("NTaxHour");
            entity.Property(e => e.Salary)
                .HasMaxLength(20)
                .HasComment("投保薪資");
            entity.Property(e => e.SalaryHurt)
                .HasMaxLength(20)
                .HasComment("職災投保薪資");
            entity.Property(e => e.ScheduleId)
                .HasComment("班表代碼")
                .HasColumnName("Schedule_ID");
            entity.Property(e => e.ScheduleSubId)
                .HasComment("子班表代碼")
                .HasColumnName("ScheduleSub_ID");
            entity.Property(e => e.TaxHour).HasComment("應稅時數");
            entity.Property(e => e.TempEmpName)
                .HasMaxLength(100)
                .HasComment("員工姓名");
            entity.Property(e => e.TempEmpType)
                .HasMaxLength(20)
                .HasComment("員工別");
            entity.Property(e => e.TempId)
                .HasComment("暫存編號")
                .HasColumnName("TempID");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");
            entity.Property(e => e.WorkHours).HasComment("工作時數");
            entity.Property(e => e.WorkLocationId)
                .HasComment("工作地點代碼")
                .HasColumnName("WorkLocation_ID");

            entity.HasOne(d => d.ClassGroup).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.ClassGroupId)
                .HasConstraintName("FK_TempEmp_ClassGroup");

            entity.HasOne(d => d.Class).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_TempEmp_Class");

            entity.HasOne(d => d.Company).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_TempEmp_Company");

            entity.HasOne(d => d.Dept).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_TempEmp_Dept");

            entity.HasOne(d => d.EmpData).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_TempEmp_EmpData");

            entity.HasOne(d => d.EmpType).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("FK_TempEmp_EmpType");

            entity.HasOne(d => d.Grade).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_TempEmp_Grade");

            entity.HasOne(d => d.JobFunction).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.JobFunctionId)
                .HasConstraintName("FK_TempEmp_JobFunction");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.JobTitleId)
                .HasConstraintName("FK_TempEmp_JobTitle");

            entity.HasOne(d => d.Schedule).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_TempEmp_Schedule");

            entity.HasOne(d => d.ScheduleSub).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.ScheduleSubId)
                .HasConstraintName("FK_TempEmp_ScheduleSub");

            entity.HasOne(d => d.Timetable).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.TimetableId)
                .HasConstraintName("FK_TempEmp_Timetable");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.WorkCalendarId)
                .HasConstraintName("FK_TempEmp_WorkCalendar");

            entity.HasOne(d => d.WorkLocation).WithMany(p => p.TempEmps)
                .HasForeignKey(d => d.WorkLocationId)
                .HasConstraintName("FK_TempEmp_WorkLocation");
        });

        modelBuilder.Entity<Timetable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TIMETABLE");

            entity.ToTable("Timetable");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(1)
                .HasComment("作息類別代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("作息類別名稱");
            entity.Property(e => e.OffType)
                .HasMaxLength(1)
                .HasComment("休假類型");
            entity.Property(e => e.WorkFlag).HasComment("是否要上班");

            entity.HasOne(d => d.Company).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Timetable_Company");
        });

        modelBuilder.Entity<TimetableSet>(entity =>
        {
            entity.ToTable("TimetableSet");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EndValue).HasComment("結束值(小時)");
            entity.Property(e => e.StartValue).HasComment("起始值(小時)");
            entity.Property(e => e.TaxableHours)
                .IsRequired()
                .HasDefaultValueSql("((1))")
                .HasComment("應稅加班時數1:應稅 0:免稅");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.TimetableSetRate).HasComment("倍率");

            entity.HasOne(d => d.Timetable).WithMany(p => p.TimetableSets)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableSet_Timetable");
        });

        modelBuilder.Entity<Tran>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TRAN");

            entity.ToTable("Tran");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_Tran").IsUnique();

            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別代碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員代碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("異動原因");
            entity.Property(e => e.TranType)
                .HasMaxLength(50)
                .HasComment("異動類型(離職=L/復職=B/資遣=O/退休=R/留停=W/內部異動=I/班表異動=S/全部=null)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員代碼");

            entity.HasOne(d => d.Company).WithMany(p => p.Trans)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tran_Company");
        });

        modelBuilder.Entity<TransferBank>(entity =>
        {
            entity.ToTable("TransferBank");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BankId)
                .HasComment("銀行代碼")
                .HasColumnName("Bank_ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.DiskFlag).HasComment("轉出磁片註記");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("表單編號");
            entity.Property(e => e.ReportFlag).HasComment("報表註記");
            entity.Property(e => e.SalaryTypeId)
                .HasComment("薪資類別代碼")
                .HasColumnName("SalaryType_ID");
            entity.Property(e => e.TotalAmount).HasComment("總金額");
            entity.Property(e => e.TransferDate)
                .HasComment("轉帳日期")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Bank).WithMany(p => p.TransferBanks)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("FK_TransferBank_Bank");

            entity.HasOne(d => d.Company).WithMany(p => p.TransferBanks)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransferBank_Company");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.TransferBanks)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_TransferBank_SalaryType");
        });

        modelBuilder.Entity<TrialEvaluationRecord>(entity =>
        {
            entity.ToTable("TrialEvaluationRecord");

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.AssumeDate).HasComment("到職日");
            entity.Property(e => e.Awl)
                .HasComment("曠職時數(ESS)")
                .HasColumnType("decimal(10, 3)");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CounselorEmpDataId).HasComment("單位輔導人員識別碼(ESS)");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EmpDataId).HasComment("員工識別碼");
            entity.Property(e => e.ExpectedDate).HasComment("預計離職日(評核結果不合格)");
            entity.Property(e => e.ExtendDate).HasComment("延長期滿日(評核結果延長試用)");
            entity.Property(e => e.JobTitleId).HasComment("職稱識別碼");
            entity.Property(e => e.LateLe).HasComment("遲到早退次數(ESS)");
            entity.Property(e => e.NotifyDate).HasComment("寄送通知日期");
            entity.Property(e => e.NotifyUid)
                .HasComment("寄送通知識別UID")
                .HasColumnName("NotifyUId");
            entity.Property(e => e.PersonalLeave)
                .HasComment("事假(時)(ESS)")
                .HasColumnType("decimal(10, 3)");
            entity.Property(e => e.SickLeave)
                .HasComment("病假(時)(ESS)")
                .HasColumnType("decimal(10, 3)");
            entity.Property(e => e.TotalScore).HasComment("期滿分數(ESS)");
            entity.Property(e => e.TrailDate).HasComment("試用期滿日");
            entity.Property(e => e.TrialEvaluationType).HasComment("評核類別(10=一般人員/20=主管)");
            entity.Property(e => e.TrialResult)
                .HasDefaultValueSql("((1))")
                .HasComment("評核結果(1=試用合格/2=延長試用/3=不合格/4=尚未評核)");
            entity.Property(e => e.TrialStatus)
                .HasDefaultValueSql("((10))")
                .HasComment("評核狀態(10=未寄送/20=通知承辦人/30=評核中/40=已評核)");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.TrialEvaluationRecords)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrialEvaluationRecord_Company");

            entity.HasOne(d => d.CounselorEmpData).WithMany(p => p.TrialEvaluationRecordCounselorEmpData)
                .HasForeignKey(d => d.CounselorEmpDataId)
                .HasConstraintName("FK_TrialEvaluationRecord_CounselorEmpData");

            entity.HasOne(d => d.EmpData).WithMany(p => p.TrialEvaluationRecordEmpData)
                .HasForeignKey(d => d.EmpDataId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrialEvaluationRecord_EmpData");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.TrialEvaluationRecords)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrialEvaluationRecord_JobTitle");

            entity.HasOne(d => d.TrialEvaluationSet).WithMany(p => p.TrialEvaluationRecords)
                .HasForeignKey(d => new { d.TrialEvaluationType, d.CompanyId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrialEvaluationRecord_TrialEvaluationSet");
        });

        modelBuilder.Entity<TrialEvaluationSet>(entity =>
        {
            entity.HasKey(e => new { e.TrialEvaluationType, e.CompanyId });

            entity.ToTable("TrialEvaluationSet");

            entity.Property(e => e.TrialEvaluationType).HasComment("評核類別(10=一般人員/20=主管)");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.ExtendedDay).HasComment("延長評核天數");
            entity.Property(e => e.TrialExpireDay).HasComment("試用期滿天數");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.TrialEvaluationSets)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrialEvaluationSet_Company");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_USER");

            entity.ToTable("User");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .HasComment("帳號");
            entity.Property(e => e.ChangePasswordDate)
                .HasComment("密碼變更日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.IsAdmin).HasComment("特殊權限使用者");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("使用者名稱");
            entity.Property(e => e.Password).HasComment("密碼");

            entity.HasMany(d => d.Actions).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserAction",
                    r => r.HasOne<Function>().WithMany()
                        .HasForeignKey("ActionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserActions_Function"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserActions_User"),
                    j =>
                    {
                        j.HasKey("UserId", "ActionId");
                        j.ToTable("UserActions");
                        j.IndexerProperty<int>("UserId").HasComment("使用者識別碼");
                        j.IndexerProperty<int>("ActionId").HasComment("功能識別碼");
                    });

            entity.HasMany(d => d.ActionsNavigation).WithMany(p => p.UsersNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "UserShortcut",
                    r => r.HasOne<Function>().WithMany()
                        .HasForeignKey("ActionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserShortcuts_Function"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserShortcuts_User"),
                    j =>
                    {
                        j.HasKey("UserId", "ActionId");
                        j.ToTable("UserShortcuts");
                        j.IndexerProperty<int>("UserId").HasComment("使用者識別碼");
                        j.IndexerProperty<int>("ActionId").HasComment("功能識別碼");
                    });

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Role"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_User"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("UserRole");
                        j.IndexerProperty<int>("UserId").HasComment("使用者識別碼");
                        j.IndexerProperty<int>("RoleId").HasComment("角色識別碼");
                    });
        });

        modelBuilder.Entity<VwDept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_Dept");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.DeptAbbr).HasMaxLength(500);
            entity.Property(e => e.DeptNameEn).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ManagerEmpId).HasMaxLength(50);
            entity.Property(e => e.ManagerEmpName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.ParentDeptCode).HasMaxLength(50);
            entity.Property(e => e.ParentDeptName).HasMaxLength(500);
        });

        modelBuilder.Entity<VwEmpDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_EmpData");

            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.CompanyEmail).HasMaxLength(100);
            entity.Property(e => e.DeptCode).HasMaxLength(50);
            entity.Property(e => e.DeptName).HasMaxLength(500);
            entity.Property(e => e.DeptNameEn).HasMaxLength(500);
            entity.Property(e => e.EmpId).HasMaxLength(50);
            entity.Property(e => e.EmpName).HasMaxLength(100);
            entity.Property(e => e.EmpNameEn).HasMaxLength(100);
            entity.Property(e => e.JobTitleCode).HasMaxLength(50);
            entity.Property(e => e.JobTitleName).HasMaxLength(50);
            entity.Property(e => e.JobTitleNameEn)
                .HasMaxLength(50)
                .HasColumnName("JobTitleNameEN");
        });

        modelBuilder.Entity<WelfareTaxCycle>(entity =>
        {
            entity.ToTable("WelfareTaxCycle");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("所得開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("建立者代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EndDate)
                .HasComment("所得結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.FormNo)
                .HasMaxLength(15)
                .HasComment("所得彙整批號");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.UpdateDate)
                .HasComment("更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("更新者代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.WelfareTaxCycles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxCycle_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.WelfareTaxCycleCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxCycle_User");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.WelfareTaxCycles)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxCycle_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.WelfareTaxCycleUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_WelfareTaxCycle_User1");
        });

        modelBuilder.Entity<WelfareTaxDeal>(entity =>
        {
            entity.ToTable("WelfareTaxDeal");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("資料建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("資料建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號/統一編號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.IncomeTax).HasComment("扣繳稅額");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYearMonth)
                .HasMaxLength(6)
                .HasComment("所得年月");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定標記");
            entity.Property(e => e.PayAmount).HasComment("給付總額");
            entity.Property(e => e.PayDate)
                .HasComment("給付日期")
                .HasColumnType("datetime");
            entity.Property(e => e.SalaryFormNo)
                .HasMaxLength(15)
                .HasComment("發心批號");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料主檔代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo)
                .HasMaxLength(15)
                .HasComment("所得稅彙總批號");
            entity.Property(e => e.TaxRate).HasComment("扣稅率");
            entity.Property(e => e.TaxableIncome).HasComment("應稅金額");
            entity.Property(e => e.UpdateDate)
                .HasComment("資料更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("資料更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.WelfareTaxDeals)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxDeal_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.WelfareTaxDealCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxDeal_User");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.WelfareTaxDeals)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxDeal_IncomeTaxType");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.WelfareTaxDeals)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxDeal_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.WelfareTaxDealUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_WelfareTaxDeal_User1");
        });

        modelBuilder.Entity<WelfareTaxSum>(entity =>
        {
            entity.ToTable("WelfareTaxSum");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CopiesCount).HasComment("份數");
            entity.Property(e => e.EndTransNumber)
                .HasMaxLength(12)
                .HasComment("AUT流水號迄");
            entity.Property(e => e.IncomeTax).HasComment("扣繳稅額");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定註記");
            entity.Property(e => e.StartTransNumber)
                .HasMaxLength(12)
                .HasComment("AUT流水號起");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo)
                .HasMaxLength(15)
                .HasComment("所得稅匯總批號");
            entity.Property(e => e.TaxType)
                .HasMaxLength(4)
                .HasComment("所得稅類別代碼");
            entity.Property(e => e.TaxableIncome).HasComment("應稅金額");

            entity.HasOne(d => d.Company).WithMany(p => p.WelfareTaxSums)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxSum_Company");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.WelfareTaxSums)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxSum_IncomeTaxType");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.WelfareTaxSums)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxSum_TaxArea");
        });

        modelBuilder.Entity<WelfareTaxTran>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ApplyDate)
                .HasComment("扣繳日期")
                .HasColumnType("datetime");
            entity.Property(e => e.ArchiveType)
                .HasMaxLength(1)
                .HasComment("彙總型態(A:年度/F:提前)");
            entity.Property(e => e.Aut)
                .HasMaxLength(12)
                .HasComment("所得彙總資料明細編號")
                .HasColumnName("AUT");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CreateDate)
                .HasComment("資料建立日期")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasComment("資料建立人員代碼")
                .HasColumnName("CreateUser_ID");
            entity.Property(e => e.EmpDataId)
                .HasComment("員工代碼")
                .HasColumnName("EmpData_ID");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(12)
                .HasComment("身分證字號/統一編號")
                .HasColumnName("IDNumber");
            entity.Property(e => e.IncomeTax).HasComment("扣繳稅額");
            entity.Property(e => e.IncomeTaxTypeId)
                .HasComment("所得稅類別代碼")
                .HasColumnName("IncomeTaxType_ID");
            entity.Property(e => e.IncomeYear)
                .HasMaxLength(4)
                .HasComment("所得年度");
            entity.Property(e => e.LockFlag).HasComment("資料鎖定註記");
            entity.Property(e => e.NationId)
                .HasComment("國籍代碼")
                .HasColumnName("Nation_ID");
            entity.Property(e => e.PayAmount).HasComment("給付總額");
            entity.Property(e => e.PayerAddress)
                .HasMaxLength(100)
                .HasComment("所得人地址");
            entity.Property(e => e.PayerName)
                .HasMaxLength(50)
                .HasComment("所得人姓名");
            entity.Property(e => e.PayerType)
                .HasMaxLength(1)
                .HasComment("所得人身分別(Y:員工/N:非員工/C:公司)");
            entity.Property(e => e.TaxAreaId)
                .HasComment("稅籍資料主檔代碼")
                .HasColumnName("TaxArea_ID");
            entity.Property(e => e.TaxFormNo)
                .HasMaxLength(15)
                .HasComment("所得稅彙總批號");
            entity.Property(e => e.TaxRate).HasComment("扣稅率");
            entity.Property(e => e.TaxableIncome).HasComment("應稅金額");
            entity.Property(e => e.UpdateDate)
                .HasComment("資料更新日期")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdateUserId)
                .HasComment("資料更新人員代碼")
                .HasColumnName("UpdateUser_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.WelfareTaxTrans)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxTrans_Company");

            entity.HasOne(d => d.CreateUser).WithMany(p => p.WelfareTaxTranCreateUsers)
                .HasForeignKey(d => d.CreateUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxTrans_User");

            entity.HasOne(d => d.EmpData).WithMany(p => p.WelfareTaxTrans)
                .HasForeignKey(d => d.EmpDataId)
                .HasConstraintName("FK_WelfareTaxTrans_EmpData");

            entity.HasOne(d => d.IncomeTaxType).WithMany(p => p.WelfareTaxTrans)
                .HasForeignKey(d => d.IncomeTaxTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxTrans_IncomeTaxType");

            entity.HasOne(d => d.Nation).WithMany(p => p.WelfareTaxTrans)
                .HasForeignKey(d => d.NationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxTrans_Nation");

            entity.HasOne(d => d.TaxArea).WithMany(p => p.WelfareTaxTrans)
                .HasForeignKey(d => d.TaxAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WelfareTaxTrans_TaxArea");

            entity.HasOne(d => d.UpdateUser).WithMany(p => p.WelfareTaxTranUpdateUsers)
                .HasForeignKey(d => d.UpdateUserId)
                .HasConstraintName("FK_WelfareTaxTrans_User1");
        });

        modelBuilder.Entity<WorkCalendar>(entity =>
        {
            entity.ToTable("WorkCalendar");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BeginDate)
                .HasComment("開始日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("代碼");
            entity.Property(e => e.CompanyId)
                .HasComment("公司別代碼")
                .HasColumnName("Company_ID");
            entity.Property(e => e.Cycle)
                .HasMaxLength(31)
                .HasComment("循環設定");
            entity.Property(e => e.EndDate)
                .HasComment("結束日期")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasComment("工作曆名稱");

            entity.HasOne(d => d.Company).WithMany(p => p.WorkCalendars)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkCalendar_Company");
        });

        modelBuilder.Entity<WorkCalendarHoliday>(entity =>
        {
            entity.ToTable("WorkCalendarHoliday");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CycleFlag).HasComment("是否影響循環");
            entity.Property(e => e.HolidayDate)
                .HasComment("休假日期")
                .HasColumnType("datetime");
            entity.Property(e => e.TimetableId)
                .HasComment("作息類別代碼")
                .HasColumnName("Timetable_ID");
            entity.Property(e => e.WorkCalendarId)
                .HasComment("行事曆代碼")
                .HasColumnName("WorkCalendar_ID");

            entity.HasOne(d => d.Timetable).WithMany(p => p.WorkCalendarHolidays)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkCalendarHoliday_Timetable");

            entity.HasOne(d => d.WorkCalendar).WithMany(p => p.WorkCalendarHolidays)
                .HasForeignKey(d => d.WorkCalendarId)
                .HasConstraintName("FK_WorkCalendarHoliday_WorkCalendar");
        });

        modelBuilder.Entity<WorkLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WORK_LOCATION");

            entity.ToTable("WorkLocation");

            entity.HasIndex(e => new { e.Code, e.CompanyId }, "UX_WorkLocation").IsUnique();

            entity.Property(e => e.Id).HasComment("自動流水號");
            entity.Property(e => e.BeginDate).HasComment("生效日");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("工作地點代碼");
            entity.Property(e => e.CompanyId).HasComment("公司別識別碼");
            entity.Property(e => e.CreateDate).HasComment("建立日期");
            entity.Property(e => e.CreateUserId).HasComment("建立人員識別碼");
            entity.Property(e => e.EndDate).HasComment("到期日");
            entity.Property(e => e.Memo)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("工作地點名稱");
            entity.Property(e => e.UpdateDate).HasComment("更新日期");
            entity.Property(e => e.UpdateUserId).HasComment("更新人員識別碼");

            entity.HasOne(d => d.Company).WithMany(p => p.WorkLocations)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkLocation_Company");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
