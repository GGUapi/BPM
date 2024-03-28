using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyCard
{
    public int Id { get; set; }

    /// <summary>
    /// 批次識別值
    /// </summary>
    public int? BatchNo { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string CardNo { get; set; } = null!;

    /// <summary>
    /// 刷卡時間
    /// </summary>
    public DateTime ClockInTime { get; set; }

    /// <summary>
    /// 轉入方式(1程式2ESS線上打卡3匯入E補刷卡申請)
    /// </summary>
    public string? ClockInType { get; set; }

    /// <summary>
    /// 進出別(01:上班/02:下班)
    /// </summary>
    public string ClockInWay { get; set; } = null!;

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 0:正常刷卡/1:忘記刷卡/2:忘記帶卡
    /// </summary>
    public string ClockInReason { get; set; } = null!;

    /// <summary>
    /// 檢查註記
    /// </summary>
    public string CheckFlag { get; set; } = null!;

    /// <summary>
    /// 核准(y:是/n:否/e:異常)
    /// </summary>
    public string Approved { get; set; } = null!;

    public string? FormNo { get; set; }

    /// <summary>
    /// 說明
    /// </summary>
    public string? Reason { get; set; }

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

    public string? DataFrom { get; set; }

    public string? Lat { get; set; }

    public string? Lng { get; set; }

    public string? Address { get; set; }

    public int? RelayId { get; set; }

    /// <summary>
    /// 代申請人員工代碼
    /// </summary>
    public int? ApplyEmpDataId { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員代碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    public virtual EmpDatum? ApplyEmpData { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual DutyCardRelay? Relay { get; set; }
}
