using System.ComponentModel;

namespace OASWeb.ViewModels
{
    /// <summary>
    /// 進行中表單資料
    /// </summary>
    public class ProcessDataViewModel
    {
        public List<ProcessDataCurrentStatus> currentStatus { get; set; }
        [DisplayName("資料總筆數")]
        public int totalCount { get; set; }
        [DisplayName("表單編號")]
        public string serialID { get; set; }
        [DisplayName("表單主旨")]
        public string formSubject { get; set; }
        [DisplayName("表單識別碼")]
        public string diagramID { get; set; }
        [DisplayName("表單名稱")]
        public string diagramName { get; set; }
        [DisplayName("填單時間")]
        public string applicantDateTime { get; set; }
        [DisplayName("表單唯一識別碼")]
        public string requisitionID { get; set; }
        [DisplayName("流程關卡ID")]
        public string processing { get; set; }
        [DisplayName("表單識別碼")]
        public string identify { get; set; }
        
        public int webGenerator { get; set; }
        [DisplayName("起單時間")]
        public DateTime timeStart { get; set; }
        [DisplayName("申請人部門名稱")]
        public string deptName { get; set; }
        [DisplayName("申請人姓名")]
        public string applicantName { get; set; }
        [DisplayName("申請人帳號")]
        public string applicantID { get; set; }
        
        public string formContentLink { get; set; }
        
        public string photograph { get; set; }
        [DisplayName("系統代碼")]
        public string systemType { get; set; }
        [DisplayName("系統名稱")]
        public string SystemName { get; set; }
        [DisplayName("導頁URL")]
        public string redirectURL { get; set; }
    }
    public partial class ProcessDataCurrentStatus {
        [DisplayName("表單唯一識別碼")]
        public string requisitionID { get; set; }
        [DisplayName("狀態")]
        public int status { get; set; }
        
        public object hostRequisition { get; set; }
        [DisplayName("流程關卡代碼")]
        public string processID { get; set; }
        [DisplayName("流程關卡名稱")]
        public string processName { get; set; }
        [DisplayName("關卡簽核人姓名")]
        public string approverName { get; set; }
        
        public int closeType { get; set; }
        
        public object closer { get; set; }
        
        public string lang { get; set; }
        
        public object hostProcessID { get; set; }
        [DisplayName("流程識別碼")]
        public string diagramID { get; set; }
        
        public object hostDiagramID { get; set; }
        
        public object hostProcessName { get; set; }
        
        public object hostLangProcessName { get; set; }


    }
}
