using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SyscomBPM.ViewModels.S300F040601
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

        [DisplayName("自訂義-會辦處室(會辦特定人)1")]
        public string? DptMan1 { get; set; }//自訂義-會辦處室(會辦特定人)
        [DisplayName("自訂義-會辦處室(會辦特定人)2")]
        public string? DptMan2 { get; set; }//自訂義-會辦處室(會辦特定人)
        [DisplayName("自訂義-會辦處室(會辦特定人)3")]
        public string? DptMan3 { get; set; }//自訂義-會辦處室(會辦特定人)
        [DisplayName("自訂義-會辦處室(會辦特定人)4")]
        public string? DptMan4 { get; set; }//自訂義-會辦處室(會辦特定人)
        [DisplayName("自訂義-會辦處室(會辦特定人)5")]
        public string? DptMan5 { get; set; }//自訂義-會辦處室(會辦特定人)
        [DisplayName("自訂義-QEMPID")]
        public string? qempid { get; set; }
    }
}