namespace OASWeb.ApiModels.Flow
{
    public class ApproveSimpleReq
    {
   
        public string processID { get; set; }
        public string approverID { get; set; }
        public string approverDept { get; set; }
        public string requisitionID { get; set; }
        public string userLang { get; set; }
        public string result { get; set; }
        public string dynaAddType { get; set; }
        public string dynamicApproverID { get; set; }
        public string comment { get; set; }
        public string resultPrompt { get; set; }
        public object renderData { get; set; }
    }
}
