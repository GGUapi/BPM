using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class Fse7enOrgDeptInfo
{
    public string DeptId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? Boss1st { get; set; }

    public int? PartnerFlag { get; set; }

    public string? PartnerManager { get; set; }

    public string? RelatedTags { get; set; }

    public string? Stamp { get; set; }

    public string? WhoChanged { get; set; }

    public DateTime? WhenChanged { get; set; }

    public string? Email { get; set; }

    public string? HrCode { get; set; }

    public int? ExcelLimit { get; set; }

    public string? TrainingId { get; set; }

    public int? SendFlag { get; set; }

    public int? ReSendFlag { get; set; }

    public int? CategoryId { get; set; }

    public int? CheckFlag { get; set; }

    public string? SqlString { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? Remark { get; set; }

    public string? CcList { get; set; }

    public string? CcListId { get; set; }

    public string? CcListValue { get; set; }
}
