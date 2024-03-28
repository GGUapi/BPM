using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DutyCardRelay
{
    public int Id { get; set; }

    public int? BatchNo { get; set; }

    public string CardNo { get; set; } = null!;

    /// <summary>
    /// 刷卡時間
    /// </summary>
    public DateTime ClockInTime { get; set; }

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

    public int? SignEmpDataId { get; set; }

    /// <summary>
    /// 簽核狀態 0:已送出 1:簽核中 2:已核准 3:退回 9:取消
    /// </summary>
    public int? SignStatus { get; set; }

    public string? FormNo { get; set; }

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

    /// <summary>
    /// 是否破棄
    /// </summary>
    public bool? Failure { get; set; }

    /// <summary>
    /// 代申請人員工代碼
    /// </summary>
    public int? ApplyEmpDataId { get; set; }

    public virtual EmpDatum? ApplyEmpData { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DutyCard> DutyCards { get; set; } = new List<DutyCard>();

    public virtual EmpDatum EmpData { get; set; } = null!;
}
