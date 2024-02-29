namespace OASWeb.ApiModels.Withdraw
{// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class WithdrawResult
    {
        public bool checkCancelAuth { get; set; }
        public bool withdrawOK { get; set; }
    }

    public class WithdrawRes
    {
        public Withdraw withdraw { get; set; }
    }

    public class Withdraw
    {
        public WithdrawResult result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

}
