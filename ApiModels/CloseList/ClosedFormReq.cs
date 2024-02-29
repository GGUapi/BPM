namespace OASWeb.ApiModels.CloseList
{
    public class ClosedFormReq
    {
        public string identify { get; set; }
        public string guidKey { get; set; }
        public string accountID { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
    }
}
