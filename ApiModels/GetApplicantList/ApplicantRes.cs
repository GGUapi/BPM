using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.GetApplicantList
{
    public class ApplicantRes
    {
        [JsonPropertyName("getApplicantList")]
        public GetApplicantList getApplicantList;
    }
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public partial class Datum
    {
        [JsonPropertyName("NewForm")]
        public List<NewForm> NewForm;

        [JsonPropertyName("folderGuid")]
        public string folderGuid;

        [JsonPropertyName("folderName")]
        public string folderName;

        [JsonPropertyName("displayName")]
        public string displayName;

        [JsonPropertyName("identify")]
        public string identify;

        [JsonPropertyName("applicantFormLink")]
        public string applicantFormLink;
    }

    public partial class GetApplicantList
    {
        [JsonPropertyName("data")]
        public List<Datum> data;

        [JsonPropertyName("successful")]
        public bool? successful;

        [JsonPropertyName("message")]
        public object message;
    }

    public partial class NewForm
    {
        [JsonPropertyName("identify")]
        public string identify;
    }
}
