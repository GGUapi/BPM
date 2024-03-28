using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpMember
{
    /// <summary>
    /// 自動流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 員工代碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 稱謂代碼
    /// </summary>
    public int RelativesId { get; set; }

    /// <summary>
    /// 成員姓名
    /// </summary>
    public string? MemberName { get; set; }

    /// <summary>
    /// 成員英文姓名
    /// </summary>
    public string? MemberNameEn { get; set; }

    /// <summary>
    /// 成員身份證字號
    /// </summary>
    public string? MemberIdnumber { get; set; }

    /// <summary>
    /// 居留證號
    /// </summary>
    public string? ResidenceNo { get; set; }

    /// <summary>
    /// 護照號碼
    /// </summary>
    public string? PassportNo { get; set; }

    /// <summary>
    /// 成員生日
    /// </summary>
    public DateTime? MemberBirthday { get; set; }

    /// <summary>
    /// 是否參加眷保
    /// </summary>
    public bool Insurance { get; set; }

    /// <summary>
    /// 是否同住
    /// </summary>
    public bool Cohabit { get; set; }

    /// <summary>
    /// 居留證起始日
    /// </summary>
    public DateTime? ResidenceBeginDate { get; set; }

    /// <summary>
    /// 居留證結束日
    /// </summary>
    public DateTime? ResidenceEndDate { get; set; }

    /// <summary>
    /// 護照起始日
    /// </summary>
    public DateTime? PassportBeginDate { get; set; }

    /// <summary>
    /// 護照結束日
    /// </summary>
    public DateTime? PassportEndDate { get; set; }

    /// <summary>
    /// 工作證起始日
    /// </summary>
    public DateTime? WorkPermitBeginDate { get; set; }

    /// <summary>
    /// 工作證結束日
    /// </summary>
    public DateTime? WorkPermitEndDate { get; set; }

    /// <summary>
    /// 簽證起始日
    /// </summary>
    public DateTime? VisaBeginDate { get; set; }

    /// <summary>
    /// 簽證到期日
    /// </summary>
    public DateTime? VisaEndDate { get; set; }

    /// <summary>
    /// 已故true
    /// </summary>
    public bool Deceased { get; set; }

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

    public virtual EmpDatum EmpData { get; set; } = null!;

    public virtual Relative Relatives { get; set; } = null!;
}
