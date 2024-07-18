using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiUiimportBpmprofile
{
    public string UniqueId { get; set; } = null!;

    public string? BpmprofileUniqueId { get; set; }

    public string? DisplayName { get; set; }

    public string? ImportKey { get; set; }

    public string? SqlUniqueId { get; set; }

    public string? Identify { get; set; }

    public string? CompanyId { get; set; }

    public string? UiUniqueId { get; set; }

    public string? SubjectField { get; set; }

    public string? SourceFieldsMap { get; set; }

    public string? SourceFieldMappingSetting { get; set; }

    public string? TargetFieldMappingSetting { get; set; }

    public string? DataMapperSchemaInput { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? Creator { get; set; }

    public DateTime? LastModifyTime { get; set; }

    public string? LastEditor { get; set; }

    public int? SortOrder { get; set; }

    public int? Enabled { get; set; }
}
