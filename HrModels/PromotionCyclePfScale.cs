using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PromotionCyclePfScale
{
    /// <summary>
    /// 晉陞批號設定識別碼
    /// </summary>
    public int PromotionCycleId { get; set; }

    /// <summary>
    /// 考評等第識別碼
    /// </summary>
    public int PfScaleId { get; set; }

    /// <summary>
    /// 考評等第數量
    /// </summary>
    public int PfScaleAmount { get; set; }

    /// <summary>
    /// 數學符號(me=大於等於/m=大於/e=等於/l=小於/le=小於等於)
    /// </summary>
    public string MathKind { get; set; } = null!;

    public virtual PfScale PfScale { get; set; } = null!;

    public virtual PromotionCycle PromotionCycle { get; set; } = null!;
}
