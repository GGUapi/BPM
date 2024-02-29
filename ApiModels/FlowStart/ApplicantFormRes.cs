namespace OASWeb.ApiModels.FlowStart
{
   
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class ApplicantFormResData
    {
    }

    public partial class FlowExec
    {
        public Result result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class FlowReached
    {
        public string requests { get; set; }
        public string result { get; set; }
    }

    public partial class Result
    {
        public string status { get; set; }
        public ApplicantFormResData data { get; set; }
        public FlowReached flowReached { get; set; }
    }

    public class ApplicantFormRes
    {
        public FlowExec flowExec { get; set; }
    }


}
