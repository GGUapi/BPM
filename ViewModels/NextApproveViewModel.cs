using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OASWeb.ViewModels
{
    public class NextApproveViewModel
    {
        [Display(Name = "表單唯一識別碼")]
        public string RequisitionID { get; set; }
        [Display(Name = "待簽核人帳號")]
        public string ApproverID { get; set; }
        [Display(Name = "待簽核人部門代碼")]
        public string ApproverDept { get; set; }
        [Display(Name = "申請單申請時間")]
        public string ApplicantDateTime { get; set; }
        [Display(Name = "流程代號")]
        public string DiagramID { get; set; }
        [Display(Name = "流程名稱")]
        public string DiagramName { get; set; }
        [Display(Name = "待簽核人名稱")]
        public string ApproverName { get; set; }
        [Display(Name = "待簽核人部門名稱")]
        public string ApproverDeptName { get; set; }
        [Display(Name = "申請人帳號")]
        public string ApplicantID { get; set; }
        [Display(Name = "申請人部門代碼")]
        public string ApplicantDept { get; set; }
        [Display(Name = "申請人姓名")]
        public string ApplicantName { get; set; }
        [Display(Name = "申請人部門名稱")]
        public string ApplicantDeptName { get; set; }
        [Display(Name = "HR 簽核狀態")]
        public string HrStatus { get; set; }
        [Display(Name = "申請單 URL")]
        public string RedirectURL { get; set; }
        [Display(Name = "系統代碼")]
        public string SystemType { get; set; }
        [Display(Name = "系統名稱")]
        public string SystemName { get; set; }
        [Display(Name = "資料總筆數")]
        public int TotalCount { get; set; }
        [Display(Name = "表單識別碼")]
        public string Identify { get; set; }
        [Display(Name = "表單編號")]
        public string SerialID { get; set; }

        [Display(Name = "簽核狀態")]
        public string StatusDesc { get; set; }

        [Display(Name = "目前步驟")]
        public string ProcessName { get; set; }
    }
}
