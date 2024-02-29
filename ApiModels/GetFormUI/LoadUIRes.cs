namespace OASWeb.ApiModels.GetFormUI
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class LoadUIData
    {
        public Result result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class Result
    {
        public string uniqueID { get; set; }
        public string bpmProfileUniqueID { get; set; }
        public string hash { get; set; }
        public string renderData { get; set; }

        /// <summary>
        /// 這裡面會放 每個關卡 特定欄位的資訊
        ///         "manager1": {
            //        "type": "compulsoryShow",
            //        "activity": true
            //    },
            //    "manager2": {
            //        "type": "hide",
            //        "activity": true
            //    }
            //},
        /// </summary>
        public object processFieldControl { get; set; }
        
    }
    public partial class ProcessFieldControl {
        public Dictionary<string, FieldControl> fields { get; set; }

    }
    public class LoadUIRes
    {
        public LoadUIData loadUIData { get; set; }
    }
    public partial class FieldControl
    {
        public string type { get; set; }
        public bool activity { get; set; }
    }
}
