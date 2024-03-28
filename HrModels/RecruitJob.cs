using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitJob
{
    public int Id { get; set; }

    /// <summary>
    /// 代碼
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 招募狀態
    /// </summary>
    public int? StatusId { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 送件對象
    /// </summary>
    public int? DeliveryObjectId { get; set; }

    /// <summary>
    /// 送件窗口
    /// </summary>
    public int? DeliveryWindowId { get; set; }

    /// <summary>
    /// 送件類別
    /// </summary>
    public int? DeliveryTypeId { get; set; }

    /// <summary>
    /// 用人公司
    /// </summary>
    public string? WorkCompany { get; set; }

    /// <summary>
    /// 工作地點
    /// </summary>
    public string? WorkLocation { get; set; }

    /// <summary>
    /// 要求年資
    /// </summary>
    public int? AskSeniority { get; set; }

    /// <summary>
    /// 職缺類別
    /// </summary>
    public int? JobTypeId { get; set; }

    /// <summary>
    /// 技術條件
    /// </summary>
    public string? AskSkill { get; set; }

    /// <summary>
    /// 其他需求條件
    /// </summary>
    public string? OtherSkill { get; set; }

    /// <summary>
    /// 請款方式
    /// </summary>
    public int? PaymentTypeId { get; set; }

    /// <summary>
    /// 合約月數
    /// </summary>
    public int? ContractMonth { get; set; }

    /// <summary>
    /// 客戶預算(起)
    /// </summary>
    public double? CostL { get; set; }

    /// <summary>
    /// 客戶預算(迄)
    /// </summary>
    public double? CostT { get; set; }

    /// <summary>
    /// 駐點核薪
    /// </summary>
    public double? SendSalary { get; set; }

    /// <summary>
    /// 預計報到時間
    /// </summary>
    public string? SendStart { get; set; }

    /// <summary>
    /// 預計派駐結束
    /// </summary>
    public string? SendClose { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 公司別
    /// </summary>
    public int? CompanyId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<DeliveryDatum> DeliveryData { get; set; } = new List<DeliveryDatum>();

    public virtual DeliveryObject? DeliveryObject { get; set; }

    public virtual ErmOption? DeliveryType { get; set; }

    public virtual DeliveryWindow? DeliveryWindow { get; set; }

    public virtual JobType? JobType { get; set; }

    public virtual ErmOption? PaymentType { get; set; }

    public virtual ICollection<RecruitDatum> RecruitData { get; set; } = new List<RecruitDatum>();

    public virtual ErmOption? Status { get; set; }
}
