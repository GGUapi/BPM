using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class PromotionEmp
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 晉陞批號識別碼
    /// </summary>
    public int PromotionCycleId { get; set; }

    /// <summary>
    /// 員工編號識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 單位名稱識別碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 職稱識別碼
    /// </summary>
    public int? JobTitleId { get; set; }

    /// <summary>
    /// 職務識別碼
    /// </summary>
    public int? JobFunctionId { get; set; }

    /// <summary>
    /// 職等識別碼
    /// </summary>
    public int? GradeId { get; set; }

    /// <summary>
    /// 職級識別碼
    /// </summary>
    public int? PositionId { get; set; }

    /// <summary>
    /// 任現職日期
    /// </summary>
    public DateTime PresentDate { get; set; }

    /// <summary>
    /// 學歷得分
    /// </summary>
    public decimal? EducationScore { get; set; }

    /// <summary>
    /// 年資得分
    /// </summary>
    public decimal? YearScore { get; set; }

    /// <summary>
    /// 考核得分
    /// </summary>
    public decimal? PfScaleScore { get; set; }

    /// <summary>
    /// 獎懲得分
    /// </summary>
    public decimal? AwardScore { get; set; }

    /// <summary>
    /// 訓練進修得分
    /// </summary>
    public decimal? TrainingScore { get; set; }

    /// <summary>
    /// 語言能力得分
    /// </summary>
    public decimal? LangScore { get; set; }

    /// <summary>
    /// 晉陞資格(0=不通過/1=通過)
    /// </summary>
    public bool PromotionStatus { get; set; }

    /// <summary>
    /// 備註(晉陞資格=不通過，此欄位必填)
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdateDate { get; set; }

    /// <summary>
    /// 更新人員識別碼
    /// </summary>
    public int? UpdateUserId { get; set; }

    /// <summary>
    /// 建立日期
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員識別碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual Dept Dept { get; set; } = null!;

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual Grade? Grade { get; set; }

    public virtual JobFunction? JobFunction { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Position? Position { get; set; }

    public virtual PromotionCycle PromotionCycle { get; set; } = null!;
}
