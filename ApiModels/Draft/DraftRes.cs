namespace OASWeb.ApiModels.Draft
{
     
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class DraftDatum
    {
        public int totalCount { get; set; }
        public DateTime savedTime { get; set; }
        public int uniqueID { get; set; }
        public int refill { get; set; }
        public string requisitionID { get; set; }
        public string identify { get; set; }
        public string displayName { get; set; }
        public string formSubject { get; set; }
        public int refill1 { get; set; }
        public string formSubject1 { get; set; }
        public int webGenerator { get; set; }
        public string applicantFormLink { get; set; }
    }

    public partial class GetDraftList
    {
        public List<DraftDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class DraftRes
    {
        public GetDraftList getDraftList { get; set; }
    }


}
