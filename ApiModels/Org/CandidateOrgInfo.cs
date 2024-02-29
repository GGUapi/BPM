using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Org
{
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public class GetCandidateList
    {
        [JsonPropertyName("data")]
        public List<CandidateData> data { get; set; }
        
        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("message")]
        public object message { get; set; }
    }
    public partial class CandidateData {
        [JsonPropertyName("approverID")]
        public string approverID { get; set; }

        [JsonPropertyName("autoCounter")]
        public int autoCounter { get; set; }

        [JsonPropertyName("approverName")]
        public string approverName { get; set; }

        [JsonPropertyName("btnPerv")]
        public string btnPerv { get; set; }

        [JsonPropertyName("btnNext")]
        public string btnNext { get; set; }

        [JsonPropertyName("btnReplace")]
        public string btnReplace { get; set; }

        [JsonPropertyName("btnRemove")]
        public string btnRemove { get; set; }

        [JsonPropertyName("sortOrder")]
        public int sortOrder { get; set; }

        [JsonPropertyName("actionFlag")]
        public int actionFlag { get; set; }

        [JsonPropertyName("approverDeptName")]
        public string approverDeptName { get; set; }

        [JsonPropertyName("approverDept")]
        public string approverDept { get; set; }

        [JsonPropertyName("processEntryCount")]
        public int processEntryCount { get; set; }
    }
    public class CandidateOrgInfo
    {
        [JsonPropertyName("getCandidateList")]
        public GetCandidateList getCandidateList { get; set; }
    }

}
