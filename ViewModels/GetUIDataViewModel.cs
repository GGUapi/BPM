using System.Text.Json.Serialization;

namespace OASWeb.ViewModels
{
    public class GetUIDataViewModel
    {

        [JsonPropertyName("result")]
        public RResult Result;

        [JsonPropertyName("successful")]
        public bool? Successful;

        [JsonPropertyName("message")]
        public object Message;


        public partial class RResult
        {
            [JsonPropertyName("data")]
            public List<Datum> Data;
        }

        public partial class Datum
        {
            [JsonPropertyName("displayName")]
            public string DisplayName;

            [JsonPropertyName("renderData")]
            public string RenderData;

            [JsonPropertyName("renderSchema")]
            public string RenderSchema;

            [JsonPropertyName("renderSchemaEvents")]
            public string RenderSchemaEvents;

            [JsonPropertyName("renderSchemaEventsMap")]
            public string RenderSchemaEventsMap;

            [JsonPropertyName("renderSchemaMap")]
            public string RenderSchemaMap;

            [JsonPropertyName("formSchemaMap")]
            public string FormSchemaMap;

            [JsonPropertyName("imgURL")]
            public string ImgURL;

            [JsonPropertyName("version")]
            public string Version;
        }
    }
}
