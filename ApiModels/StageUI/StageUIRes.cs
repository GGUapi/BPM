namespace OASWeb.ApiModels.StageUI
{
 
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Body
    {
        public string id { get; set; }
        public string name { get; set; }
        public string component { get; set; }
        public int column { get; set; }
        public Display display { get; set; }
        public Props props { get; set; }
        public string dataType { get; set; }
    }

    public class Display
    {
        public bool disabled { get; set; }
        public object hide { get; set; }
    }

    public class Input
    {
    }

    public class Label
    {
        public bool hide { get; set; }
        public string text { get; set; }
        public List<TextEditableDatum> textEditableData { get; set; }
    }

    public class Props
    {
        public UiLoader uiLoader { get; set; }
        public Label label { get; set; }
        public Input input { get; set; }
    }

    public class StageUIRes
    {
        public string id { get; set; }
        public string component { get; set; }
        public List<Body> body { get; set; }
    }

    public class TextEditableDatum
    {
        public string type { get; set; }
        public string text { get; set; }
    }

    public class UiLoader
    {
        public string uniqueID { get; set; }
    }


}
