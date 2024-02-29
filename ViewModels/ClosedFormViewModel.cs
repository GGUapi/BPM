using System.ComponentModel;

namespace OASWeb.ViewModels
{
    public class ClosedFormViewModel
    {
        [DisplayName("流程識別碼")]
        public string diagramID { get; set; }
        [DisplayName("流程名稱")]
        public string diagramName { get; set; }
        [DisplayName("表單識別碼")]
        public string identify { get; set; }
        [DisplayName("資料筆數")]
        public int totalCount { get; set; }
        public int fileCounts { get; set; }
        [DisplayName("優先權")]
        public int priority { get; set; }
        [DisplayName("表單唯一識別碼")]
        public string requisitionID { get; set; }
        [DisplayName("表單編號")]
        public string serialID { get; set; }
        [DisplayName("申請時間")]
        public string applicantDateTime { get; set; }
        public int closeType { get; set; }
        public object closerName { get; set; }
        public object closeTime { get; set; }
        public string formSubject { get; set; }
        [DisplayName("簽核完成時間")]
        public string timeLastAction { get; set; }
        [DisplayName("狀態")]
        public string status { get; set; }
        [DisplayName("狀態說明")]
        public string statusCaption { get; set; }
        public string formContentLink { get; set; }

        /// <summary>
        /// 系統代碼
        /// </summary>
        [DisplayName("系統別")]
        public string systemType { get; set; }
        [DisplayName("系統名稱")]
        public string systemName { get; set; }

        /// <summary>
        /// 系統申請單導頁 URL
        /// </summary>
        public string redirectURL { get; set; }
    }
}
