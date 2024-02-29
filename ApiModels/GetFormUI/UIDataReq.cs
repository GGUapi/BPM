using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.GetFormUI
{
    public class UIDataReq
    {
        [JsonPropertyName("requests")]
        public List<Request> requests;

        [JsonPropertyName("projects")]
        public List<Project> projects;

        [JsonPropertyName("loginID")]
        public object? loginID;

        [JsonPropertyName("offer")]
        public string offer= "MTY5ODczMjc4MQ==";
    }
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public partial class Parameter
    {
        [JsonPropertyName("uniqueID")]
        public string uniqueID;

        [JsonPropertyName("type")]
        public string type= "Processing";

        [JsonPropertyName("compatibilityVersion")]
        public int? compatibilityVersion=1;

        [JsonPropertyName("deployVersion")]
        public int? deployVersion=0;

        [JsonPropertyName("saveVersion")]
        public string saveVersion= "1.1.3";
    }

    public partial class Project
    {
        [JsonPropertyName("system")]
        public string system;

        [JsonPropertyName("className")]
        public string className;

        [JsonPropertyName("projectName")]
        public string projectName;

        [JsonPropertyName("connection")]
        public string connection;

        [JsonPropertyName("isDefault")]
        public bool? isDefault;
    }

    public partial class Request
    {
        [JsonPropertyName("system")]
        public string system= "One.UI";

        [JsonPropertyName("model")]
        public string model= "GetUIData";

        [JsonPropertyName("parameters")]
        public List<Parameter> parameters;

        [JsonPropertyName("ParentUniqueID")]
        public object ParentUniqueID;

        [JsonPropertyName("isReSend")]
        public bool? isReSend=false;

        [JsonPropertyName("type")]
        public string type= "api";
    }

 


}
