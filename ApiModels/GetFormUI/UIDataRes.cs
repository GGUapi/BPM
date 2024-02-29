using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.GetFormUI
{
    public class UIDataRes
    {
        [JsonPropertyName("getUIData")]
        public GetUIData getUIData;
    }

    public partial class UiDatum
    {
        [JsonPropertyName("displayName")]
        public string displayName;

        [JsonPropertyName("renderData")]
        public string renderData;

        [JsonPropertyName("renderSchema")]
        public string renderSchema;

        [JsonPropertyName("renderSchemaEvents")]
        public string renderSchemaEvents;

        [JsonPropertyName("renderSchemaEventsMap")]
        public string renderSchemaEventsMap;

        [JsonPropertyName("renderSchemaMap")]
        public string renderSchemaMap;

        [JsonPropertyName("formSchemaMap")]
        public string formSchemaMap;

        [JsonPropertyName("imgURL")]
        public string imgURL;

        [JsonPropertyName("version")]
        public string version;
    }

    public partial class GetUIData
    {
        [JsonPropertyName("result")]
        public Result result;

        [JsonPropertyName("successful")]
        public bool? successful;

        [JsonPropertyName("message")]
        public object message;
    }

    public partial class Result
    {
        [JsonPropertyName("data")]
        public List<UiDatum> data;
    }

}

