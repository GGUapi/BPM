using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Candicate
{// Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public partial class ApproveCandidateList
    {
        [JsonPropertyName("result")]
        public Result result { get; set; }

        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("message")]
        public object message { get; set; }
    }

    public partial class Parameters
    {
        [JsonPropertyName("types")]
        public string types { get; set; }

        [JsonPropertyName("identify")]
        public string identify { get; set; }

        [JsonPropertyName("requisitionID")]
        public string requisitionID { get; set; }

        [JsonPropertyName("processID")]
        public string processID { get; set; }

        [JsonPropertyName("approverID")]
        public string approverID { get; set; }

        [JsonPropertyName("approverDept")]
        public string approverDept { get; set; }

        [JsonPropertyName("dynaAddType")]
        public int dynaAddType { get; set; }

        [JsonPropertyName("dynamicApproverID")]
        public string dynamicApproverID { get; set; }

        [JsonPropertyName("resultPrompt")]
        public string resultPrompt { get; set; }

        [JsonPropertyName("result")]
        public int result { get; set; }

        [JsonPropertyName("comment")]
        public string comment { get; set; }

        [JsonPropertyName("cAutoCounter")]
        public int cAutoCounter { get; set; }

        [JsonPropertyName("cSortOrder")]
        public int cSortOrder { get; set; }

        [JsonPropertyName("cApproverID")]
        public string cApproverID { get; set; }

        [JsonPropertyName("cApproverDept")]
        public string cApproverDept { get; set; }

        [JsonPropertyName("cProcessEntryCount")]
        public int cProcessEntryCount { get; set; }

        [JsonPropertyName("returnCode")]
        public int returnCode { get; set; }
    }

    public partial class Result
    {
        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("msg")]
        public string msg { get; set; }

        [JsonPropertyName("parameters")]
        public Parameters parameters { get; set; }
    }

    public class AssignCandidateRes
    {
        [JsonPropertyName("approveCandidateList")]
        public ApproveCandidateList approveCandidateList { get; set; }
    }

}
