namespace OASWeb.ApiModels.Draft
{
 
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class DraftData
    {
    }

    public partial class FlowExec
    {
        public DraftResult result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class FlowReached
    {
        public string requests { get; set; }
        public string result { get; set; }
    }

    public partial class DraftResult
    {
        public string status { get; set; }
        public DraftData data { get; set; }
        public FlowReached flowReached { get; set; }
    }

    public class SaveDraftRes
    {
        public FlowExec flowExec { get; set; }
    }


}
