using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpContract
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 契約代碼
    /// </summary>
    public int ContractId { get; set; }

    /// <summary>
    /// 合約類型
    /// </summary>
    public string ContractType { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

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
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// 簽約日期
    /// </summary>
    public DateTime SignDate { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual User CreateUser { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual User? UpdateUser { get; set; }
}
