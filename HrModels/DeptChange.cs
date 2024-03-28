using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class DeptChange
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 表單編號
    /// </summary>
    public string FormNo { get; set; } = null!;

    /// <summary>
    /// ESS申請單號
    /// </summary>
    public string FormNoEss { get; set; } = null!;

    /// <summary>
    /// 員工異動申請單號
    /// </summary>
    public string? EmpChangeFormNo { get; set; }

    /// <summary>
    /// 單位識別碼
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 單位異動類別(manager=主管異動/rename=更名/merged=合併/dissolve=裁撤/ordinary=一般異動)
    /// </summary>
    public string DeptChangeType { get; set; } = null!;

    /// <summary>
    /// 申請日期
    /// </summary>
    public DateTime ApplyDate { get; set; }

    /// <summary>
    /// 申請人
    /// </summary>
    public int? ApplyUserId { get; set; }

    /// <summary>
    /// ESS申請人
    /// </summary>
    public int? ApplyUserEssId { get; set; }

    /// <summary>
    /// 核准日期
    /// </summary>
    public DateTime ApprovedDate { get; set; }

    /// <summary>
    /// 異動生效日
    /// </summary>
    public DateTime ExecutionDate { get; set; }

    /// <summary>
    /// 異動原因說明
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// 異動結果
    /// </summary>
    public string? ChangeResult { get; set; }

    /// <summary>
    /// 異動狀態(1=已更新/0=尚未更新)
    /// </summary>
    public bool ChangeStatus { get; set; }

    /// <summary>
    /// 異動方式(m=手動/a=自動)
    /// </summary>
    public string? ChangeWay { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 併入單位識別碼
    /// </summary>
    public int? MergedDeptId { get; set; }

    /// <summary>
    /// 單位名稱
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 單位英文名稱
    /// </summary>
    public string? DeptNameEn { get; set; }

    /// <summary>
    /// 單位主管員工代碼
    /// </summary>
    public int? ManagerEmpDataId { get; set; }

    /// <summary>
    /// 上層部門代碼
    /// </summary>
    public int? ParentDeptId { get; set; }

    /// <summary>
    /// 單位描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 單位簡稱
    /// </summary>
    public string? DeptAbbr { get; set; }

    /// <summary>
    /// 單位類別(一級單位=10/二級單位=20/其他單位=30)
    /// </summary>
    public int? DeptType { get; set; }

    /// <summary>
    /// 所屬職系
    /// </summary>
    public int? DeptContentId { get; set; }

    /// <summary>
    /// 職掌
    /// </summary>
    public string? Duties { get; set; }

    /// <summary>
    /// 生效日
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 到期日
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 單位名稱(異動後)
    /// </summary>
    public string? NewName { get; set; }

    /// <summary>
    /// 單位英文名稱(異動後)
    /// </summary>
    public string? NewDeptNameEn { get; set; }

    /// <summary>
    /// 單位主管員工代碼(異動後)
    /// </summary>
    public int? NewManagerEmpDataId { get; set; }

    /// <summary>
    /// 上層部門代碼(異動後)
    /// </summary>
    public int? NewParentDeptId { get; set; }

    /// <summary>
    /// 單位描述(異動後)
    /// </summary>
    public string? NewDescription { get; set; }

    /// <summary>
    /// 單位簡稱(異動後)
    /// </summary>
    public string? NewDeptAbbr { get; set; }

    /// <summary>
    /// 單位類別(一級單位=10/二級單位=20/其他單位=30)(異動後)
    /// </summary>
    public int? NewDeptType { get; set; }

    /// <summary>
    /// 所屬職系(異動後)
    /// </summary>
    public int? NewDeptContentId { get; set; }

    /// <summary>
    /// 職掌(異動後)
    /// </summary>
    public string? NewDuties { get; set; }

    /// <summary>
    /// 生效日(異動後)
    /// </summary>
    public DateTime? NewBeginDate { get; set; }

    /// <summary>
    /// 到期日(異動後)
    /// </summary>
    public DateTime? NewEndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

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
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 建立人員代碼
    /// </summary>
    public int? CreateUserId { get; set; }

    public virtual User? ApplyUser { get; set; }

    public virtual EmpDatum? ApplyUserEss { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Dept Dept { get; set; } = null!;

    public virtual DeptContent? DeptContent { get; set; }

    public virtual EmpDatum? ManagerEmpData { get; set; }

    public virtual Dept? MergedDept { get; set; }

    public virtual DeptContent? NewDeptContent { get; set; }

    public virtual EmpDatum? NewManagerEmpData { get; set; }

    public virtual Dept? NewParentDept { get; set; }

    public virtual Dept? ParentDept { get; set; }
}
