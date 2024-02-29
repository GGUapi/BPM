namespace OASWeb.ApiModels.UIBpmProfile
{
     
    public partial class DiagramDatum
    {
        public string identify { get; set; }
        public string diagramID { get; set; }
        public string diagramName { get; set; }
        public int sortID { get; set; }
    }

    public partial class GetBpmDiagramList
    {
        public List<DiagramDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class BpmDiagramInfoRes
    {
        public GetBpmDiagramList getBpmDiagramList { get; set; }
    }
}
