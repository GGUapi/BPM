namespace OASWeb.ApiModels.Flow
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class GetCrossOriginUrl
    {
        /// <summary>
        /// XML content
        /// </summary>
        public string result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class ForeseeRes
    {
        public GetCrossOriginUrl getCrossOriginUrl { get; set; }
    }
}
