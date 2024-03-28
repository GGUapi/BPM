using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class User
{
    public int Id { get; set; }

    /// <summary>
    /// 帳號
    /// </summary>
    public string Account { get; set; } = null!;

    /// <summary>
    /// 使用者名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 密碼
    /// </summary>
    public string Password { get; set; } = null!;

    /// <summary>
    /// 特殊權限使用者
    /// </summary>
    public bool IsAdmin { get; set; }

    /// <summary>
    /// 密碼變更日期
    /// </summary>
    public DateTime? ChangePasswordDate { get; set; }

    public string Email { get; set; } = null!;

    public virtual ICollection<BatchSchedule> BatchSchedules { get; set; } = new List<BatchSchedule>();

    public virtual ICollection<BonusExcludeDept> BonusExcludeDepts { get; set; } = new List<BonusExcludeDept>();

    public virtual ICollection<BonusTypeDetail> BonusTypeDetails { get; set; } = new List<BonusTypeDetail>();

    public virtual ICollection<CasualCycle> CasualCycleCreateUsers { get; set; } = new List<CasualCycle>();

    public virtual ICollection<CasualCycle> CasualCycleUpdateUsers { get; set; } = new List<CasualCycle>();

    public virtual ICollection<CompanyHealthAdd> CompanyHealthAdds { get; set; } = new List<CompanyHealthAdd>();

    public virtual ICollection<CompanyUser> CompanyUsers { get; set; } = new List<CompanyUser>();

    public virtual ICollection<DeliveryUpload> DeliveryUploads { get; set; } = new List<DeliveryUpload>();

    public virtual ICollection<DeptChange> DeptChanges { get; set; } = new List<DeptChange>();

    public virtual ICollection<DutyCard> DutyCards { get; set; } = new List<DutyCard>();

    public virtual ICollection<DutyMonthCycle> DutyMonthCycleCreateUsers { get; set; } = new List<DutyMonthCycle>();

    public virtual ICollection<DutyMonthCycle> DutyMonthCycleUpdateUsers { get; set; } = new List<DutyMonthCycle>();

    public virtual ICollection<DutyMonthResult> DutyMonthResultCreateUsers { get; set; } = new List<DutyMonthResult>();

    public virtual ICollection<DutyMonthResult> DutyMonthResultUpdateUsers { get; set; } = new List<DutyMonthResult>();

    public virtual ICollection<DutyRecord> DutyRecords { get; set; } = new List<DutyRecord>();

    public virtual ICollection<EmpContract> EmpContractCreateUsers { get; set; } = new List<EmpContract>();

    public virtual ICollection<EmpContract> EmpContractUpdateUsers { get; set; } = new List<EmpContract>();

    public virtual ICollection<EmpDataWork> EmpDataWorkCreateUsers { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpDataWork> EmpDataWorkUpdateUsers { get; set; } = new List<EmpDataWork>();

    public virtual ICollection<EmpEnforcelimit> EmpEnforcelimitCreateUsers { get; set; } = new List<EmpEnforcelimit>();

    public virtual ICollection<EmpEnforcelimit> EmpEnforcelimitUpdateUsers { get; set; } = new List<EmpEnforcelimit>();

    public virtual ICollection<EmpGuarantee> EmpGuarantees { get; set; } = new List<EmpGuarantee>();

    public virtual ICollection<EmpHealthAdd> EmpHealthAdds { get; set; } = new List<EmpHealthAdd>();

    public virtual ICollection<EmpHealth> EmpHealthCreateUsers { get; set; } = new List<EmpHealth>();

    public virtual ICollection<EmpHealth> EmpHealthUpdateUsers { get; set; } = new List<EmpHealth>();

    public virtual ICollection<EmpInsureCostAdjust> EmpInsureCostAdjustCreateUsers { get; set; } = new List<EmpInsureCostAdjust>();

    public virtual ICollection<EmpInsureCostAdjust> EmpInsureCostAdjustUpdateUsers { get; set; } = new List<EmpInsureCostAdjust>();

    public virtual ICollection<EmpJobAssume> EmpJobAssumeCreateUsers { get; set; } = new List<EmpJobAssume>();

    public virtual ICollection<EmpJobAssume> EmpJobAssumeUpdateUsers { get; set; } = new List<EmpJobAssume>();

    public virtual ICollection<EmpLabor> EmpLaborCreateUsers { get; set; } = new List<EmpLabor>();

    public virtual ICollection<EmpLabor> EmpLaborUpdateUsers { get; set; } = new List<EmpLabor>();

    public virtual ICollection<EmpOvertimeRelay> EmpOvertimeRelays { get; set; } = new List<EmpOvertimeRelay>();

    public virtual ICollection<EmpOvertime> EmpOvertimes { get; set; } = new List<EmpOvertime>();

    public virtual ICollection<EmpRestRewardDetail> EmpRestRewardDetailCreateUsers { get; set; } = new List<EmpRestRewardDetail>();

    public virtual ICollection<EmpRestRewardDetail> EmpRestRewardDetailUpdateUsers { get; set; } = new List<EmpRestRewardDetail>();

    public virtual ICollection<EmpRetirement> EmpRetirements { get; set; } = new List<EmpRetirement>();

    public virtual ICollection<EmpSalary> EmpSalaryCreateUsers { get; set; } = new List<EmpSalary>();

    public virtual ICollection<EmpSalary> EmpSalaryUpdateUsers { get; set; } = new List<EmpSalary>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjustCreateUsers { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<EmpWorkAdjust> EmpWorkAdjustUpdateUsers { get; set; } = new List<EmpWorkAdjust>();

    public virtual ICollection<EmpWriteOffAbsent> EmpWriteOffAbsentCreateUsers { get; set; } = new List<EmpWriteOffAbsent>();

    public virtual ICollection<EmpWriteOffAbsent> EmpWriteOffAbsentUpdateUsers { get; set; } = new List<EmpWriteOffAbsent>();

    public virtual ICollection<HealthAdd> HealthAddCreateUsers { get; set; } = new List<HealthAdd>();

    public virtual ICollection<HealthAdd> HealthAddUpdateUsers { get; set; } = new List<HealthAdd>();

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjustCreateUsers { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxAdjust> IncomeTaxAdjustUpdateUsers { get; set; } = new List<IncomeTaxAdjust>();

    public virtual ICollection<IncomeTaxCycle> IncomeTaxCycleCreateUsers { get; set; } = new List<IncomeTaxCycle>();

    public virtual ICollection<IncomeTaxCycle> IncomeTaxCycleUpdateUsers { get; set; } = new List<IncomeTaxCycle>();

    public virtual ICollection<IncomeTaxDeal> IncomeTaxDeals { get; set; } = new List<IncomeTaxDeal>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPersonCreateUsers { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxPerson> IncomeTaxPersonUpdateUsers { get; set; } = new List<IncomeTaxPerson>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTranCreateUsers { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<IncomeTaxTran> IncomeTaxTranUpdateUsers { get; set; } = new List<IncomeTaxTran>();

    public virtual ICollection<LeaveReward> LeaveRewardCreateUsers { get; set; } = new List<LeaveReward>();

    public virtual ICollection<LeaveRewardDetail> LeaveRewardDetailCreateUsers { get; set; } = new List<LeaveRewardDetail>();

    public virtual ICollection<LeaveRewardDetail> LeaveRewardDetailUpdateUsers { get; set; } = new List<LeaveRewardDetail>();

    public virtual ICollection<LeaveReward> LeaveRewardUpdateUsers { get; set; } = new List<LeaveReward>();

    public virtual ICollection<ParametersFlex> ParametersFlexCreateUsers { get; set; } = new List<ParametersFlex>();

    public virtual ICollection<ParametersFlex> ParametersFlexUpdateUsers { get; set; } = new List<ParametersFlex>();

    public virtual ICollection<PayCalculateLog> PayCalculateLogs { get; set; } = new List<PayCalculateLog>();

    public virtual ICollection<RecruitUpload> RecruitUploads { get; set; } = new List<RecruitUpload>();

    public virtual ICollection<RestReward> RestRewardCreateUsers { get; set; } = new List<RestReward>();

    public virtual ICollection<RestRewardDetail> RestRewardDetailCreateUsers { get; set; } = new List<RestRewardDetail>();

    public virtual ICollection<RestRewardDetail> RestRewardDetailUpdateUsers { get; set; } = new List<RestRewardDetail>();

    public virtual ICollection<RestReward> RestRewardUpdateUsers { get; set; } = new List<RestReward>();

    public virtual ICollection<SalaryDatum> SalaryDatumCreateUsers { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<SalaryDatum> SalaryDatumUpdateUsers { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<SalaryPay> SalaryPayCreateUsers { get; set; } = new List<SalaryPay>();

    public virtual ICollection<SalaryPay> SalaryPayUpdateUsers { get; set; } = new List<SalaryPay>();

    public virtual ICollection<SalaryType> SalaryTypeCreateUsers { get; set; } = new List<SalaryType>();

    public virtual ICollection<SalaryType> SalaryTypeUpdateUsers { get; set; } = new List<SalaryType>();

    public virtual ICollection<ScheduleChangeLog> ScheduleChangeLogs { get; set; } = new List<ScheduleChangeLog>();

    public virtual ICollection<ScheduleUploadLog> ScheduleUploadLogs { get; set; } = new List<ScheduleUploadLog>();

    public virtual ICollection<SysEventLog> SysEventLogs { get; set; } = new List<SysEventLog>();

    public virtual ICollection<SysLoginLog> SysLoginLogs { get; set; } = new List<SysLoginLog>();

    public virtual ICollection<WelfareTaxCycle> WelfareTaxCycleCreateUsers { get; set; } = new List<WelfareTaxCycle>();

    public virtual ICollection<WelfareTaxCycle> WelfareTaxCycleUpdateUsers { get; set; } = new List<WelfareTaxCycle>();

    public virtual ICollection<WelfareTaxDeal> WelfareTaxDealCreateUsers { get; set; } = new List<WelfareTaxDeal>();

    public virtual ICollection<WelfareTaxDeal> WelfareTaxDealUpdateUsers { get; set; } = new List<WelfareTaxDeal>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTranCreateUsers { get; set; } = new List<WelfareTaxTran>();

    public virtual ICollection<WelfareTaxTran> WelfareTaxTranUpdateUsers { get; set; } = new List<WelfareTaxTran>();

    public virtual ICollection<Function> Actions { get; set; } = new List<Function>();

    public virtual ICollection<Function> ActionsNavigation { get; set; } = new List<Function>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
