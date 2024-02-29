namespace OASWeb.ApiModels.GetFormUI
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class FormMasterDatum
    {
        public string requisitionID { get; set; }
        public string diagramID { get; set; }
        public string applicantDept { get; set; }
        public string applicantDeptName { get; set; }
        public string applicantID { get; set; }
        public string applicantName { get; set; }
        public string fillerID { get; set; }
        public string fillerName { get; set; }
        public DateTime applicantDateTime { get; set; }
        public int priority { get; set; }
        public int draftFlag { get; set; }
        public object flowActivated { get; set; }
    }

    public partial class GetBpmFormMaster
    {
        public List<FormMasterDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class FormMasterData
    {
        public GetBpmFormMaster getBpmFormMaster { get; set; }
    }


}
