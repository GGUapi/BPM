using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpGroup
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 團保參數代碼
    /// </summary>
    public int GroupInsureId { get; set; }

    /// <summary>
    /// 狀態
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// 投保人姓名
    /// </summary>
    public string InsureName { get; set; } = null!;

    /// <summary>
    /// 投保人身份證字號
    /// </summary>
    public string InsureIdnumber { get; set; } = null!;

    /// <summary>
    /// 投保人生日
    /// </summary>
    public DateTime InsureBirthDay { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 個人負擔
    /// </summary>
    public double PersonalMoney { get; set; }

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double CompanyMoney { get; set; }

    /// <summary>
    /// 投保金額
    /// </summary>
    public double InsureMoney { get; set; }

    /// <summary>
    /// 上月未扣
    /// </summary>
    public double? Unpay { get; set; }

    /// <summary>
    /// 註記
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 經辦工作
    /// </summary>
    public string? WorkWay { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual GroupInsure GroupInsure { get; set; } = null!;
}
