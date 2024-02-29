using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Candicate
{
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public class AssignCanidateParameter
    {
        [JsonPropertyName("types")]
        public string types { get; set; }

        [JsonPropertyName("Identify")]
        public string Identify { get; set; }

        [JsonPropertyName("RequisitionID")]
        public string RequisitionID { get; set; }

        [JsonPropertyName("ProcessID")]
        public string ProcessID { get; set; }

        [JsonPropertyName("ApproverID")]
        public string ApproverID { get; set; }

        [JsonPropertyName("ApproverDept")]
        public string ApproverDept { get; set; }

        [JsonPropertyName("DynaAddType")]
        public int DynaAddType { get; set; }

        [JsonPropertyName("DynamicApproverID")]
        public string DynamicApproverID { get; set; }

        [JsonPropertyName("Result")]
        public int Result { get; set; }

        [JsonPropertyName("Comment")]
        public string Comment { get; set; }

        [JsonPropertyName("ResultPrompt")]
        public string ResultPrompt { get; set; }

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

        [JsonPropertyName("ProjectName")]
        public string ProjectName { get; set; }

        [JsonPropertyName("Class")]
        public string Class { get; set; }

        [JsonPropertyName("Project")]
        public string Project { get; set; }
    }

    public class Project
    {
        [JsonPropertyName("system")]
        public string system { get; set; }

        [JsonPropertyName("className")]
        public string className { get; set; }

        [JsonPropertyName("projectName")]
        public string projectName { get; set; }

        [JsonPropertyName("connection")]
        public string connection { get; set; }

        [JsonPropertyName("isDefault")]
        public bool isDefault { get; set; }
    }

    public class AssignCanidateRequest
    {
        [JsonPropertyName("system")]
        public string system { get; set; }

        [JsonPropertyName("model")]
        public string model { get; set; }

        [JsonPropertyName("parameters")]
        public List<AssignCanidateParameter> parameters { get; set; }

        [JsonPropertyName("ParentUniqueID")]
        public object ParentUniqueID { get; set; }

        [JsonPropertyName("isReSend")]
        public bool isReSend { get; set; }

        [JsonPropertyName("type")]
        public string type { get; set; }
    }

    public class AssignCanidateReq
    {
        [JsonPropertyName("requests")]
        public List<AssignCanidateRequest> requests { get; set; }

        [JsonPropertyName("projects")]
        public List<Project> projects { get; set; }

        [JsonPropertyName("loginID")]
        public object loginID { get; set; }

        [JsonPropertyName("offer")]
        public string offer { get; set; }
    }

 
}
