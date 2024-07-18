using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SyscomBPM.ViewModels.S200F010112
{
    [PrimaryKey("RequisitionID")]
    public class BbViewModel
    {

        [DisplayName("新人類申請單編號")]
        public string? SerialID { get; set; }

        [DisplayName("表單唯一識別碼")]
        public string? RequisitionID { get; set; }

        [DisplayName("BPM 表單識別碼")]
        public string Identify { get; set; }

        [DisplayName("BPM 表單編號")]
        public string? FormID { get; set; }

        [DisplayName("申請人帳號")]
        public string Applicant { get; set; }
        [DisplayName("申請人")]
        public string ApplicantName { get; set; }
        [DisplayName("申請單位ID")]
        public string ApplicantDept { get; set; }
        [DisplayName("申請單位")]
        public string ApplicantDeptName { get; set; }
        [DisplayName("申請日期")]
        public string ApplicantDate { get; set; }

        [DisplayName("備註")]
        public string? Remark { get; set; }

        [DisplayName("簽核意見")]
        public string? Comments { get; set; }


        [DisplayName("撤回原因")]
        public string? WithdrawReason { get; set; }

        [DisplayName("導頁URL")]
        public string? RedirectURL { get; set; }

        public string? DynamicApproverID { get; set; }

        [DisplayName("資通處承辦人1")]
        public string officer1 { get; set; }
        [DisplayName("資通處承辦人2")]
        public string officer2 { get; set; }
        [DisplayName("業管單位")]
        public string operation_officers { get; set; }
    }
}