using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpSend
{
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 工作地點代碼
    /// </summary>
    public int WorkLocationId { get; set; }

    /// <summary>
    /// 派駐類別(M:總公司/L:當地)
    /// </summary>
    public string? SendType { get; set; }

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual WorkLocation WorkLocation { get; set; } = null!;
}
