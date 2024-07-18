using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiUiimportDatum
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? ImportKey { get; set; }

    public string? UiuniqueId { get; set; }

    public string? RenderData { get; set; }

    public string? RenderSchema { get; set; }

    public string? RenderSchemaEvents { get; set; }

    public string? RenderSchemaEventsMap { get; set; }

    public string? RenderSchemaMap { get; set; }

    public string? FormSchemaMap { get; set; }

    public string? ImgUrl { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? ParentUniqueId { get; set; }

    public string? ParentName { get; set; }
}
