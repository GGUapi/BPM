namespace OASWeb.ApiModels.CloseList
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class ClosedCurrentStatus
    {
        public string requisitionID { get; set; }
        public int status { get; set; }
        public object hostRequisition { get; set; }
        public object processID { get; set; }
        public object processName { get; set; }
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

    public partial class ClosedFormDatum
    {
        public List<ClosedCurrentStatus> currentStatus { get; set; }
        public int totalCount { get; set; }
        public int fileCounts { get; set; }
        public int priority { get; set; }
        public string requisitionID { get; set; }
        public string serialID { get; set; }
        public string applicantDateTime { get; set; }
        public int closeType { get; set; }
        public object closerName { get; set; }
        public object closeTime { get; set; }
        public string formSubject { get; set; }
        public string timeLastAction { get; set; }
        public int status { get; set; }
        public string statusCaption { get; set; }
        public string formContentLink { get; set; }
    }

    public partial class GetClosedListFormSearch
    {
        public List<ClosedFormDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class ClosedFormRes
    {
        public GetClosedListFormSearch getClosedListFormSearch { get; set; }
    }


   
}
