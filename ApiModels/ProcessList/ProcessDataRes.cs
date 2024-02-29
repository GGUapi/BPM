namespace OASWeb.ApiModels.ProcessList
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class CurrentStatus
    {
        public string requisitionID { get; set; }
        public int status { get; set; }
        public object hostRequisition { get; set; }
        public string processID { get; set; }
        public string processName { get; set; }
        public string approverName { get; set; }
        public int closeType { get; set; }
        public object closer { get; set; }
        public string lang { get; set; }
        public object hostProcessID { get; set; }
        public string diagramID { get; set; }
        public object hostDiagramID { get; set; }
        public object hostProcessName { get; set; }
        public object hostLangProcessName { get; set; }
    }

    public partial class ProcessDatum
    {
        public List<CurrentStatus> currentStatus { get; set; }
        public int totalCount { get; set; }
        public string serialID { get; set; }
        public string formSubject { get; set; }
        public string diagramID { get; set; }
        public string diagramName { get; set; }
        public string applicantDateTime { get; set; }
        public string requisitionID { get; set; }
        public string processing { get; set; }
        public string identify { get; set; }
        public int webGenerator { get; set; }
        public DateTime timeStart { get; set; }
        public string deptName { get; set; }
        public string applicantName { get; set; }
        public string applicantID { get; set; }
        public string formContentLink { get; set; }
        public string photograph { get; set; }
    }

    public partial class GetProcessingList
    {
        public List<ProcessDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class ProcessDataRes
    {
        public GetProcessingList getProcessingList { get; set; }
    }
 
     
}
