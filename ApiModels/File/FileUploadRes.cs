namespace OASWeb.ApiModels.File
{
    
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class FileUploadResult
    {
        public string name { get; set; }
        public string uniqueID { get; set; }
        public string downloadURL { get; set; }
    }

    public class FileUploadRes
    {
        public FileUploadResult result { get; set; }
        public bool successful { get; set; }
        public string message { get; set; }
    }


}
