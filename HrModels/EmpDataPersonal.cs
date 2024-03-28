using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class EmpDataPersonal
{
    /// <summary>
    /// 員工識別碼
    /// </summary>
    public int EmpDataId { get; set; }

    /// <summary>
    /// 戶籍電話
    /// </summary>
    public string? RegisterTel { get; set; }

    /// <summary>
    /// 戶籍地址
    /// </summary>
    public string? RegisterAddress { get; set; }

    /// <summary>
    /// 電話
    /// </summary>
    public string? Tel { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 手機
    /// </summary>
    public string? Mobile { get; set; }

    /// <summary>
    /// 個人Email
    /// </summary>
    public string? PersonalEmail { get; set; }

    /// <summary>
    /// 護照號碼
    /// </summary>
    public string? PassportNumber { get; set; }

    /// <summary>
    /// 護照姓名
    /// </summary>
    public string? PassportName { get; set; }

    /// <summary>
    /// 緊急聯絡人
    /// </summary>
    public string? EmergencyName { get; set; }

    /// <summary>
    /// 緊急聯絡人關係
    /// </summary>
    public string? EmergencyRelation { get; set; }

    /// <summary>
    /// 緊急聯絡人地址
    /// </summary>
    public string? EmergencyAddress { get; set; }

    /// <summary>
    /// 緊急聯絡人電話
    /// </summary>
    public string? EmergencyPhone { get; set; }

    /// <summary>
    /// 介紹人識別碼
    /// </summary>
    public int? IntroducerId { get; set; }

    /// <summary>
    /// 介紹人姓名
    /// </summary>
    public string? IntroducerName { get; set; }

    /// <summary>
    /// 血型
    /// </summary>
    public string? Blood { get; set; }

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
}
