namespace OASWeb.ApiModels.UIBpmProfile
{
    
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class IdentifyDatum
    {
        public string identify { get; set; }
        public string displayName { get; set; }
        public string folderGuid { get; set; }
        public string folderName { get; set; }
        public int fillerType { get; set; }
        public int emailSignType { get; set; }
        public int mobileSignType { get; set; }
        public int applicantType { get; set; }
        public int sortID { get; set; }
        public string helpContent { get; set; }
    }

    public class GetBpmIdentifyList
    {
        public List<IdentifyDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class BpmIdentifyRes
    {
        public GetBpmIdentifyList getBpmIdentifyList { get; set; }
    }


}
