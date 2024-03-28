using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class SalaryType
{
    public int Id { get; set; }

    /// <summary>
    /// 薪資類別代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 薪資類別名稱
    /// </summary>
    public string Name { get; set; } = null!;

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
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyUser> CompanyUserDutyTypes { get; set; } = new List<CompanyUser>();

    public virtual ICollection<CompanyUser> CompanyUserSalaryTypes { get; set; } = new List<CompanyUser>();

    public virtual User CreateUser { get; set; } = null!;

    public virtual ICollection<EmpSalary> EmpSalaries { get; set; } = new List<EmpSalary>();

    public virtual ICollection<EmpTransfer> EmpTransfers { get; set; } = new List<EmpTransfer>();

    public virtual ICollection<PayNoPay> PayNoPays { get; set; } = new List<PayNoPay>();

    public virtual ICollection<SalaryDatum> SalaryData { get; set; } = new List<SalaryDatum>();

    public virtual ICollection<SalaryTypeDetail> SalaryTypeDetails { get; set; } = new List<SalaryTypeDetail>();

    public virtual ICollection<TransferBank> TransferBanks { get; set; } = new List<TransferBank>();

    public virtual User? UpdateUser { get; set; }
}
