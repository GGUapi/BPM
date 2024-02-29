namespace OASWeb.ApiModels.File
{
    public class FileContent
    {
        public string Name { get; set; }
        public string ContentType { get; set; }
        public Stream FileStream { get; set; }
    }
}
