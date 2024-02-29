using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Flow
{
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public partial class ApproveResData
    {
        [JsonPropertyName("sAutoCounter")]
        public int sAutoCounter { get; set; }

        [JsonPropertyName("draftFlag")]
        public int draftFlag { get; set; }

        [JsonPropertyName("approveSample")]
        public string approveSample { get; set; }

        [JsonPropertyName("sampleList")]
        public List<object> sampleList { get; set; }

        [JsonPropertyName("childRequisitionID")]
        public string childRequisitionID { get; set; }

        [JsonPropertyName("childDiagramID")]
        public string childDiagramID { get; set; }

        [JsonPropertyName("approverID")]
        public string approverID { get; set; }

        [JsonPropertyName("approverDept")]
        public string approverDept { get; set; }

        [JsonPropertyName("approverDeptName")]
        public string approverDeptName { get; set; }

        [JsonPropertyName("approverName")]
        public string approverName { get; set; }

        [JsonPropertyName("arrivalTime")]
        public string arrivalTime { get; set; }

        [JsonPropertyName("originalApprover")]
        public string originalApprover { get; set; }

        [JsonPropertyName("originalApproverName")]
        public string originalApproverName { get; set; }

        [JsonPropertyName("timeLimit")]
        public string timeLimit { get; set; }

        [JsonPropertyName("dynaAddType")]
        public int dynaAddType { get; set; }

        [JsonPropertyName("dynamicApproverID")]
        public string dynamicApproverID { get; set; }

        [JsonPropertyName("dynamicApproverPrompt")]
        public string dynamicApproverPrompt { get; set; }

        [JsonPropertyName("result")]
        public int result { get; set; }

        [JsonPropertyName("resultPrompt")]
        public string resultPrompt { get; set; }

        [JsonPropertyName("showAgent")]
        public string showAgent { get; set; }

        [JsonPropertyName("mAppApprove")]
        public int mAppApprove { get; set; }

        [JsonPropertyName("signatureStamp")]
        public string signatureStamp { get; set; }

        [JsonPropertyName("signatureFilename")]
        public string signatureFilename { get; set; }

        [JsonPropertyName("comment")]
        public object comment { get; set; }

        [JsonPropertyName("approveTime")]
        public string approveTime { get; set; }

        [JsonPropertyName("draftMSG")]
        public string draftMSG { get; set; }

        [JsonPropertyName("waitingStatus")]
        public int waitingStatus { get; set; }

        [JsonPropertyName("rejectType")]
        public string rejectType { get; set; }

        [JsonPropertyName("agreeType")]
        public string agreeType { get; set; }

        [JsonPropertyName("signatureComment")]
        public object signatureComment { get; set; }

        [JsonPropertyName("rejectWarnTxt")]
        public string rejectWarnTxt { get; set; }

        [JsonPropertyName("agreeWarnTxt")]
        public string agreeWarnTxt { get; set; }

        [JsonPropertyName("checkAgree")]
        public bool checkAgree { get; set; }

        [JsonPropertyName("checkReject")]
        public bool checkReject { get; set; }

        [JsonPropertyName("submitConfirmFlag")]
        public string submitConfirmFlag { get; set; }

        [JsonPropertyName("isSubmit")]
        public bool isSubmit { get; set; }

        [JsonPropertyName("submitted")]
        public bool submitted { get; set; }

        [JsonPropertyName("isVerification")]
        public bool isVerification { get; set; }

        [JsonPropertyName("itemID")]
        public string itemID { get; set; }
    }

    public class FlowExec
    {
        [JsonPropertyName("result")]
        public ApproveResResult result { get; set; }

        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("message")]
        public object message { get; set; }
    }

    public class FlowReached
    {
    }

    public partial class ApproveResResult
    {
        [JsonPropertyName("status")]
        public string status { get; set; }

        [JsonPropertyName("data")]
        public ApproveRes data { get; set; }

        [JsonPropertyName("flowReached")]
        public FlowReached flowReached { get; set; }
    }

    public class ApproveRes
    {
        [JsonPropertyName("flowExec")]
        public FlowExec flowExec { get; set; }
    }
     
}
