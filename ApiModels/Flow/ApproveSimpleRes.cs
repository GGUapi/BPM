using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Flow
{
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public partial class AgreeApproveResData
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

        [JsonPropertyName("approverName")]
        public string approverName { get; set; }

        [JsonPropertyName("approverDept")]
        public string approverDept { get; set; }

        [JsonPropertyName("approverDeptName")]
        public string approverDeptName { get; set; }

        [JsonPropertyName("originalApprover")]
        public string originalApprover { get; set; }

        [JsonPropertyName("arrivalTime")]
        public string arrivalTime { get; set; }

        [JsonPropertyName("result")]
        public int result { get; set; }

        [JsonPropertyName("resultPrompt")]
        public string resultPrompt { get; set; }

        [JsonPropertyName("comment")]
        public string comment { get; set; }

        [JsonPropertyName("dynaAddType")]
        public int dynaAddType { get; set; }

        [JsonPropertyName("dynamicApproverID")]
        public string dynamicApproverID { get; set; }

        [JsonPropertyName("dynamicApproverPrompt")]
        public string dynamicApproverPrompt { get; set; }

        [JsonPropertyName("mAppApprove")]
        public int mAppApprove { get; set; }

        [JsonPropertyName("timeLimit")]
        public string timeLimit { get; set; }

        [JsonPropertyName("signatureStamp")]
        public string signatureStamp { get; set; }
    }

    public partial class AgreeFlowExec
    {
        [JsonPropertyName("result")]
        public AgreeResult result { get; set; }

        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("message")]
        public object message { get; set; }
    }

    public partial class AgreeFlowReached
    {
        [JsonPropertyName("requests")]
        public string requests { get; set; }

        [JsonPropertyName("result")]
        public string result { get; set; }
    }

    public partial class AgreeResult
    {
        [JsonPropertyName("status")]
        public string status { get; set; }

        [JsonPropertyName("data")]
        public AgreeApproveResData data { get; set; }

        [JsonPropertyName("flowReached")]
        public AgreeFlowReached flowReached { get; set; }
    }

    public class ApproveSimpleRes
    {
        [JsonPropertyName("flowExec")]
        public AgreeFlowExec flowExec { get; set; }
    }




}
