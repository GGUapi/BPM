namespace OASWeb.ApiModels.Org
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class NupSPOrgSelector
    {
        public List<NupSPOrgResult> result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class NupSPOrgResult
    {
        public int totalCount { get; set; }
        public string type { get; set; }
        public string deptID { get; set; }
        public string deptName { get; set; }
        public string title { get; set; }
        public string accountName { get; set; }
        public string accountID { get; set; }
        public int jobGrade { get; set; }
        public string titleID { get; set; }
        public string companyID { get; set; }
        public int SortOrder { get; set; }
        public string Lang { get; set; }
    }

    public class OrgInfo
    {
        public NupSPOrgSelector NupSP_OrgSelector { get; set; }
    }

}
