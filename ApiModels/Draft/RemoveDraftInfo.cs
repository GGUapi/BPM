namespace OASWeb.ApiModels.Draft
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class RemoveDraft
    {
        public Result result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class Result
    {
        public List<ResultMesg> resultMesg { get; set; }
    }

    public class ResultMesg
    {
        public string uniqueID { get; set; }
        public int status { get; set; }
        public string errorMSG { get; set; }
    }

    public class RemoveDraftInfo
    {
        public RemoveDraft removeDraft { get; set; }
    }


}
