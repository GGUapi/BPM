namespace OASWeb.ApiModels.Draft
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class  ApproveInfo
    {
        public int sAutoCounter { get; set; }
        public int draftFlag { get; set; }
        public string approveSample { get; set; }
        public List<object> sampleList { get; set; }
        public string childRequisitionID { get; set; }
        public string childDiagramID { get; set; }
        public string approverID { get; set; }
        public string approverDept { get; set; }
        public string approverDeptName { get; set; }
        public string approverName { get; set; }
        public string arrivalTime { get; set; }
        public string originalApprover { get; set; }
        public string originalApproverName { get; set; }
        public string timeLimit { get; set; }
        public int dynaAddType { get; set; }
        public string dynamicApproverID { get; set; }
        public string dynamicApproverPrompt { get; set; }
        public int result { get; set; }
        public string resultPrompt { get; set; }
        public string showAgent { get; set; }
        public int mAppApprove { get; set; }
        public string signatureStamp { get; set; }
        public string signatureFilename { get; set; }
        public string comment { get; set; }
        public string approveTime { get; set; }
        public string draftMSG { get; set; }
        public int waitingStatus { get; set; }
        public string rejectType { get; set; }
        public string agreeType { get; set; }
        public object signatureComment { get; set; }
        public string rejectWarnTxt { get; set; }
        public string agreeWarnTxt { get; set; }
        public bool checkAgree { get; set; }
        public bool checkReject { get; set; }
        public string submitConfirmFlag { get; set; }
        public bool isSubmit { get; set; }
        public bool submitted { get; set; }
        public bool isVerification { get; set; }
        public string itemID { get; set; }
    }

    public partial class FormInfo
    {
        public string diagramID { get; set; }
        public string applicantDept { get; set; }
        public string applicantDeptName { get; set; }
        public string applicantID { get; set; }
        public string applicantName { get; set; }
        public string fillerID { get; set; }
        public string fillerName { get; set; }
        public string priority { get; set; }
        public int draftFlag { get; set; }
    }

    public class SaveDraftInfo
    {
        public string Identify { get; set; }
        public string RequisitionID { get; set; }
        public string ProcessID { get; set; }
        public string ApproverID { get; set; }
        public string OriginalApprover { get; set; }
        public string ApplicantID { get; set; }
        public string UserLang { get; set; }
        public string Class { get; set; }
        public string Project { get; set; }
        public string ProjectName { get; set; }
        public string ApproverDept { get; set; }
        public string DiagramID { get; set; }
        public int AutoCounter { get; set; }
        public string ChildRequisition { get; set; }
        public int Result { get; set; }
        public int DynaAddType { get; set; }
        public string DynamicApproverID { get; set; }
        public int DraftFlag { get; set; }
        public string FillerID { get; set; }
        public string OriginalRequisitionID { get; set; }
        public ApproveInfo ApproveInfo { get; set; }
        public string RenderData { get; set; }
        public string UniqueID { get; set; }
        public FormInfo FormInfo { get; set; }
        public string BPMProfileUniqueID { get; set; }
        public string AccountID { get; set; }
        public List<object> RenderDataDiff { get; set; }
        public bool IsApiCallFunc { get; set; }
    }
 
}
