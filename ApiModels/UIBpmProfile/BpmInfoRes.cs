namespace OASWeb.ApiModels.UIBpmProfile
{
    
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Datum
    {
        public string uniqueID { get; set; }
        public string displayName { get; set; }
        public string sqlUniqueID { get; set; }
        public string identify { get; set; }
        public string companyID { get; set; }
        public object companyName { get; set; }
        public string uiUniqueID { get; set; }
        public string subjectField { get; set; }
        public int enabled { get; set; }
        public string sourceFieldMappingSetting { get; set; }
        public string targetFieldMappingSetting { get; set; }
        public string dataMapperSchemaInput { get; set; }
        public DateTime lastModifyTime { get; set; }
        public string lastEditor { get; set; }
        public DateTime createTime { get; set; }
        public string creator { get; set; }
        public int sortOrder { get; set; }
        public string uiDisplayName { get; set; }
        public string sqlDisplayName { get; set; }
    }

    public partial class GetBPMProfile
    {
        public List<Datum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class BpmInfoRes
    {
        public GetBPMProfile getBPMProfile { get; set; }
    }


}
