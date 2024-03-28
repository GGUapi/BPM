using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class GroupInsure
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    /// <summary>
    /// 名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 保險公司
    /// </summary>
    public int? InsuranceId { get; set; }

    /// <summary>
    /// 費率
    /// </summary>
    public double Rate { get; set; }

    /// <summary>
    /// 給付金額
    /// </summary>
    public double PayMoney { get; set; }

    /// <summary>
    /// 次= &apos;t&apos; ;  日=&apos;d&apos;
    /// </summary>
    public string PayUnit { get; set; } = null!;

    /// <summary>
    /// 公司負擔
    /// </summary>
    public double CompanyMoney { get; set; }

    /// <summary>
    /// &apos;元&apos;代碼為 &quot;m&quot; ; &apos;%&apos; 代碼為 &quot;p&quot;
    /// </summary>
    public string CompanyUnit { get; set; } = null!;

    /// <summary>
    /// 員工負擔
    /// </summary>
    public double EmpMoney { get; set; }

    /// <summary>
    /// &apos;元&apos;代碼為 &quot;m&quot; ; &apos;%&apos; 代碼為 &quot;p&quot;
    /// </summary>
    public string EmpUnit { get; set; } = null!;

    /// <summary>
    /// 眷屬負擔
    /// </summary>
    public double MemberMoney { get; set; }

    /// <summary>
    /// &apos;年&apos;代碼為 &quot;y&quot; ; &apos;月&apos; 代碼為 &quot;m&quot;
    /// </summary>
    public string MemberUnit { get; set; } = null!;

    /// <summary>
    /// 給付方式
    /// </summary>
    public string PayWay { get; set; } = null!;

    /// <summary>
    /// 開始日期
    /// </summary>
    public DateTime BeginDate { get; set; }

    /// <summary>
    /// 結束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 公司別代碼
    /// </summary>
    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmpGroup> EmpGroups { get; set; } = new List<EmpGroup>();

    public virtual Insurance? Insurance { get; set; }
}
