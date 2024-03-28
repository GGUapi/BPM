using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class RecruitDatum
{
    public int Id { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// 履歷編號
    /// </summary>
    public string RecruitId { get; set; } = null!;

    /// <summary>
    /// 履歷狀態
    /// </summary>
    public int? RecruitStatusId { get; set; }

    /// <summary>
    /// 招募人員姓名
    /// </summary>
    public string RecruitName { get; set; } = null!;

    /// <summary>
    /// 招募人員英文姓名
    /// </summary>
    public string? RecruitNameEn { get; set; }

    /// <summary>
    /// 身分別
    /// </summary>
    public bool NationType { get; set; }

    /// <summary>
    /// 國籍代碼
    /// </summary>
    public int NationId { get; set; }

    /// <summary>
    /// 籍貫
    /// </summary>
    public string? Hometown { get; set; }

    /// <summary>
    /// 身分證字號
    /// </summary>
    public string? Idnumber { get; set; }

    /// <summary>
    /// 健康狀況
    /// </summary>
    public string? Health { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    public string? Sex { get; set; }

    /// <summary>
    /// 身高
    /// </summary>
    public int? Height { get; set; }

    /// <summary>
    /// 體重
    /// </summary>
    public int? Weight { get; set; }

    /// <summary>
    /// 婚姻狀況
    /// </summary>
    public bool Married { get; set; }

    /// <summary>
    /// 手機號碼
    /// </summary>
    public string? Mobile { get; set; }

    /// <summary>
    /// 電話號碼
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 個人電子郵件信箱
    /// </summary>
    public string? PersonalEmail { get; set; }

    /// <summary>
    /// 應徵管道ID
    /// </summary>
    public int? RecruitOperationId { get; set; }

    /// <summary>
    /// 應徵編號
    /// </summary>
    public string? RecruitNo { get; set; }

    /// <summary>
    /// 介紹人員工代碼
    /// </summary>
    public int? IntroducerId { get; set; }

    /// <summary>
    /// 介紹人
    /// </summary>
    public string? Introducer { get; set; }

    /// <summary>
    /// 招募職缺
    /// </summary>
    public int? RecruitJobId { get; set; }

    /// <summary>
    /// 職務類別
    /// </summary>
    public int? JobTypeId { get; set; }

    /// <summary>
    /// 登錄日期
    /// </summary>
    public DateTime? RecruitDate { get; set; }

    /// <summary>
    /// 永不錄用標記
    /// </summary>
    public bool? NeverHireFlag { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 教育程度代碼
    /// </summary>
    public int? EducationId { get; set; }

    /// <summary>
    /// 學校名稱
    /// </summary>
    public string? SchoolName { get; set; }

    /// <summary>
    /// 科系類別
    /// </summary>
    public int? SchoolDeptId { get; set; }

    /// <summary>
    /// 科系名稱
    /// </summary>
    public string? DeptDescription { get; set; }

    /// <summary>
    /// 起始年月
    /// </summary>
    public string? BeginYearMonth { get; set; }

    /// <summary>
    /// 結束年月
    /// </summary>
    public string? EndYearMonth { get; set; }

    /// <summary>
    /// 是否取得學位
    /// </summary>
    public bool? Degree { get; set; }

    /// <summary>
    /// 個人興趣
    /// </summary>
    public string? Interest { get; set; }

    /// <summary>
    /// 人格特質
    /// </summary>
    public string? Personality { get; set; }

    /// <summary>
    /// 其他電腦專長
    /// </summary>
    public string? Expertise { get; set; }

    /// <summary>
    /// 訓練認證
    /// </summary>
    public string? License { get; set; }

    /// <summary>
    /// 自傳
    /// </summary>
    public string? Resume { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int? EmpDataId { get; set; }

    /// <summary>
    /// 有效年資(月)
    /// </summary>
    public int? Seniority { get; set; }

    /// <summary>
    /// 希望地點
    /// </summary>
    public string? DesiredLocation { get; set; }

    /// <summary>
    /// 希望職類
    /// </summary>
    public string? DesiredJob { get; set; }

    /// <summary>
    /// 是否追蹤
    /// </summary>
    public bool IsFollow { get; set; }

    /// <summary>
    /// 最後面試追蹤日期
    /// </summary>
    public DateTime? FollowDate { get; set; }

    /// <summary>
    /// 維護通知ID
    /// </summary>
    public Guid? EditGuid { get; set; }

    /// <summary>
    /// 維護失效時間
    /// </summary>
    public DateTime? EditEndDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DeliveryDatum> DeliveryData { get; set; } = new List<DeliveryDatum>();

    public virtual Education? Education { get; set; }

    public virtual EmpDatum? EmpData { get; set; }

    public virtual ICollection<FollowDatum> FollowData { get; set; } = new List<FollowDatum>();

    public virtual ICollection<InterviewDatum> InterviewData { get; set; } = new List<InterviewDatum>();

    public virtual JobType? JobType { get; set; }

    public virtual Nation Nation { get; set; } = null!;

    public virtual RecruitJob? RecruitJob { get; set; }

    public virtual ICollection<RecruitLang> RecruitLangs { get; set; } = new List<RecruitLang>();

    public virtual ErmOption? RecruitOperation { get; set; }

    public virtual ICollection<RecruitProject> RecruitProjects { get; set; } = new List<RecruitProject>();

    public virtual ICollection<RecruitSkill> RecruitSkills { get; set; } = new List<RecruitSkill>();

    public virtual ErmOption? RecruitStatus { get; set; }

    public virtual ICollection<RecruitUpload> RecruitUploads { get; set; } = new List<RecruitUpload>();

    public virtual SchoolDept? SchoolDept { get; set; }
}
