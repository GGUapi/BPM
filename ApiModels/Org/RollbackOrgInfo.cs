using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.Org
{
    
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public class Child
    {
        [JsonPropertyName("processID")]
        public string processID { get; set; }

        [JsonPropertyName("approverID")]
        public string approverID { get; set; }

        [JsonPropertyName("approverDept")]
        public string approverDept { get; set; }

        [JsonPropertyName("approverName")]
        public string approverName { get; set; }

        [JsonPropertyName("isAccountID")]
        public string isAccountID { get; set; }

        [JsonPropertyName("isDeptID")]
        public string isDeptID { get; set; }
    }

    public class RollbackDatum
    {
        [JsonPropertyName("child")]
        public List<Child> child { get; set; }

        [JsonPropertyName("requisitionID")]
        public string requisitionID { get; set; }

        [JsonPropertyName("processID")]
        public string processID { get; set; }

        [JsonPropertyName("diagramID")]
        public string diagramID { get; set; }

        [JsonPropertyName("processName")]
        public string processName { get; set; }

        [JsonPropertyName("whereUserID")]
        public string whereUserID { get; set; }

        [JsonPropertyName("approverName")]
        public string approverName { get; set; }

        [JsonPropertyName("isParallel")]
        public int isParallel { get; set; }

        [JsonPropertyName("reassignable")]
        public int reassignable { get; set; }

        [JsonPropertyName("lang")]
        public string lang { get; set; }
    }

    public class GetBpmRollbackList
    {
        [JsonPropertyName("data")]
        public List<RollbackDatum> data { get; set; }

        [JsonPropertyName("successful")]
        public bool successful { get; set; }

        [JsonPropertyName("message")]
        public object message { get; set; }
    }

    public class RollbackOrgInfo
    {
        [JsonPropertyName("getBpmRollbackList")]
        public GetBpmRollbackList getBpmRollbackList { get; set; }
    }


}
