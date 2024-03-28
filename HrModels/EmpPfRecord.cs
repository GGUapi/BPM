using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpPfRecord
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int EmpDataId { get; set; }

    public string EmpId { get; set; } = null!;

    public int PfPeriodId { get; set; }

    public string DataMonth { get; set; } = null!;

    public int PfScareId { get; set; }

    public decimal? Rating { get; set; }

    public int? Score { get; set; }

    public decimal? Award { get; set; }

    public int IsLocked { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreateUserId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;
}
