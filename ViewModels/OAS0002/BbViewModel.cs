using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SyscomBPM.ViewModels.OAS0002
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
        [DisplayName("語言別")]
        public List<CheckOptionModel> Languages { get; set; }
        [DisplayName("廣播範圍")]
        public List<CheckOptionModel> BroadCastAreas { get; set; }

        [Required(ErrorMessage = "開始日期必填")]
        [DisplayName("開始日期")]
        public string BroadCastStartDate { get; set; }

        [Required(ErrorMessage = "結束日期必填")]
        [DisplayName("結束日期")]
        public string BroadCastEndDate { get; set; }

        [Required(ErrorMessage = "頻率必填")]
        [DisplayName("頻率")]
        public int BroadCastFrequency { get; set; }

        [Required(ErrorMessage = "播放長度必填")]
        [DisplayName("播放長度")]
        public string PlayTime { get; set; }

        [Required(ErrorMessage = "廣播內容必填")]
        [DisplayName("廣播內容")]
        public string BroadCastContent { get; set; }


        [DisplayName("備註")]
        public string? Remark { get; set; }

        [DisplayName("科長看的欄位")]
        public string? Manager1 { get; set; }

        [DisplayName("處長看的欄位")]
        public string? Manager2 { get; set; }

        [DisplayName("簽核意見")]
        public string? Comments { get; set; }


        [DisplayName("撤回原因")]
        public string? WithdrawReason { get; set; }

        [DisplayName("導頁URL")]
        public string? RedirectURL { get; set; }

        public string? DynamicApproverID { get; set; }
    }
}