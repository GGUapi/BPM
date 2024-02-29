using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.NextApprove
{
    public class ApproveReq
    {
        [JsonPropertyName("accountID")]
        public string accountID;

        [JsonPropertyName("dataType")]
        public int? dataType;
        [JsonPropertyName("requisitionID")]
        public string requisitionID;
        [JsonPropertyName("page")]
        public int? page;
        [JsonPropertyName("pageSize")]
        public int? pageSize;
    }
}
