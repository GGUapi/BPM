using System;
using System.Collections.Generic;

namespace SyscomBPM.HrModels;

public partial class Sendsm
{
    public string Prgid { get; set; } = null!;

    public string Userid { get; set; } = null!;

    public DateTime Sysdt { get; set; }

    public decimal Smsid { get; set; }

    public string Serial { get; set; } = null!;

    public string Target { get; set; } = null!;

    public string CorpId { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public DateTime SubmitDate { get; set; }

    public DateTime? DeliverDate { get; set; }

    public string Message { get; set; } = null!;

    public string Trnsyn { get; set; } = null!;

    public string Syscd { get; set; } = null!;

    public string SmsType { get; set; } = null!;

    public string Reno { get; set; } = null!;

    public string Messageid { get; set; } = null!;

    public string Resultcode { get; set; } = null!;

    public string Resulttext { get; set; } = null!;

    public int DrPriority { get; set; }

    public string? DrStatus { get; set; }

    public DateTime? DrStatusDt { get; set; }

    public int ResendCnt { get; set; }

    public DateTime? ResendDt { get; set; }

    public string Reask { get; set; } = null!;

    public int DrStatusCnt { get; set; }
}
