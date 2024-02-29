namespace OASWeb.ApiModels.Diagram
{  
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class DiagramDatum
    {
        public List<FooterFuncButton> footerFuncButton { get; set; }
        public List<HelpContent> helpContent { get; set; }
        public List<HeaderButton> headerButton { get; set; }
        public List<IdentifySetting> identifySetting { get; set; }
        public List<ViewDiagram> viewDiagram { get; set; }
        public List<Name> name { get; set; }
        public string diagramID { get; set; }
    }

    public partial class FooterFuncButton
    {
        public int sortID { get; set; }
        public string identify { get; set; }
        public string itemID { get; set; }
        public string caption { get; set; }
        public int enabledFlag { get; set; }
        public string lang { get; set; }
        public string subType { get; set; }
    }

    public partial class GetDiagramID
    {
        public List<DiagramDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class HeaderButton
    {
        public string identify { get; set; }
        public string subType { get; set; }
        public string itemID { get; set; }
        public string caption { get; set; }
        public string targetField { get; set; }
        public int value { get; set; }
    }

    public partial class HelpContent
    {
        public string helpContent { get; set; }
    }

    public partial class IdentifySetting
    {
        public string identify { get; set; }
        public int fillerType { get; set; }
        public int emailSignType { get; set; }
        public int mobileSignType { get; set; }
        public int applicantType { get; set; }
        public int ver1 { get; set; }
        public int ver2 { get; set; }
        public int ver3 { get; set; }
        public int sortID { get; set; }
        public string filePath { get; set; }
    }

    public partial class Name
    {
        public string processID { get; set; }
        public string processName { get; set; }
    }

    public class DiagramInfo
    {
        public GetDiagramID getDiagramID { get; set; }
    }

    public partial class ViewDiagram
    {
        public string diagramPicPath { get; set; }
        public string diagramName { get; set; }
        public string diagramID { get; set; }
    }


}
