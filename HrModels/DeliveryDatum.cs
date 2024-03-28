using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeliveryDatum
{
    public int Id { get; set; }

    /// <summary>
    /// 招募人員ID
    /// </summary>
    public int RecruitDataId { get; set; }

    /// <summary>
    /// 送件日期
    /// </summary>
    public DateTime DeliveryDate { get; set; }

    /// <summary>
    /// 送件對象
    /// </summary>
    public int? DeliveryObjectId { get; set; }

    /// <summary>
    /// 招募職缺
    /// </summary>
    public int? RecruitJobId { get; set; }

    /// <summary>
    /// 送件回覆
    /// </summary>
    public int? DeliveryReplyId { get; set; }

    /// <summary>
    /// 結案日期
    /// </summary>
    public DateTime? ReplyDate { get; set; }

    /// <summary>
    /// 說明
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 報價月薪
    /// </summary>
    public double? QuotedPrice { get; set; }

    /// <summary>
    /// 送CV日期
    /// </summary>
    public DateTime? Cvdate { get; set; }

    /// <summary>
    /// 派駐日期起
    /// </summary>
    public DateTime? ExpatriateBegin { get; set; }

    /// <summary>
    /// 派駐日期迄
    /// </summary>
    public DateTime? ExpatriateEnd { get; set; }

    /// <summary>
    /// 成交月薪(未稅)
    /// </summary>
    public double? MonthSalary { get; set; }

    public virtual ICollection<DeliveryDetail> DeliveryDetails { get; set; } = new List<DeliveryDetail>();

    public virtual DeliveryObject? DeliveryObject { get; set; }

    public virtual ErmOption? DeliveryReply { get; set; }

    public virtual ICollection<DeliveryUpload> DeliveryUploads { get; set; } = new List<DeliveryUpload>();

    public virtual ICollection<InterviewDatum> InterviewData { get; set; } = new List<InterviewDatum>();

    public virtual RecruitDatum RecruitData { get; set; } = null!;

    public virtual RecruitJob? RecruitJob { get; set; }
}
