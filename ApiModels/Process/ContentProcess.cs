namespace OASWeb.ApiModels.Process
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ProcessDatum
    {
        public object hostRequisition { get; set; }
        public object hostProcessID { get; set; }
        public string requisitionID { get; set; }
        public int status { get; set; }
        public string processID { get; set; }
        public string processName { get; set; }
        public string approverName { get; set; }
        public int closeType { get; set; }
        public object closer { get; set; }
    }

    public class GetContentProcess
    {
        public List<ProcessDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class ContentProcess
    {
        public GetContentProcess getContentProcess { get; set; }
    }

     

}
