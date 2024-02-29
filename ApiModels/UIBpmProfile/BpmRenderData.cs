namespace OASWeb.ApiModels.UIBpmProfile
{    

    public partial class DataContent
    {
        public string renderData { get; set; }
        public string uniqueID { get; set; }
        public string bpmProfileUniqueID { get; set; }
    }

    public partial class GetFormData
    {
        public List<DataContent> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class RenderData
    {
        // public string hrStatus { get; set; }
        public string redirectURL { get; set; }
        //public string specificHrAccount { get; set; }
    }
    public class BpmRenderData
    {
        public GetFormData getFormData { get; set; }
    }
}
