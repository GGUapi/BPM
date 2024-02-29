namespace OASWeb.ApiModels.Reject
{  
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Parameter
    {
        public string guidKey { get; set; }
        public string? sortField = "";
        public string? sortDepends = "";
        public int? pageFlag = -1;
    }
    public partial class RenderParameter
    {
        public string linkName = "formContentLink";
    }

    public partial class Project
    {
        public string system { get; set; }
        public string className { get; set; }
        public string projectName { get; set; }
        public string connection { get; set; }
        public bool isDefault { get; set; }
    }

    public class Render
    {
        public string name = "FormContentRedirectUrlProcess";
        public RenderParameter parameters { get; set; }
    }

    public partial class Request
    {
        public string commandType = "selectText";
        public string system = "One.Bpm";
        public string model = "GetAdvSearchContent";
        public object predicate = "predicate";
        public List<Parameter> parameters { get; set; }
        public List<Render> renders { get; set; }
        public object ParentUniqueID { get; set; }
        public bool isReSend { get; set; }
        public bool isDynamicCommand { get; set; }
        public int dynamicCommandAction { get; set; }
        public string DynamicCommandTarget = "";
        public string type = "data";
    }

    public class RejectDataReq
    {
        public List<Request> requests { get; set; }
        public List<Project> projects { get; set; }
        public object loginID { get; set; }
        public string offer = "MTcwMTgwNzA3MA==";
    }
}
