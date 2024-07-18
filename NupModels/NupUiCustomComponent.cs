using System;
using System.Collections.Generic;

namespace SyscomBPM.NupModels;

public partial class NupUiCustomComponent
{
    public string UniqueId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? RenderData { get; set; }

    public string? RenderSchema { get; set; }

    public string? RenderSchemaEvents { get; set; }

    public string? RenderSchemaEventsMap { get; set; }

    public string? RenderSchemaMap { get; set; }

    public string? FormSchemaMap { get; set; }

    public string? ComponentId { get; set; }
}
