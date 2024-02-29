namespace App_Code.ApiModels.Guid
{

    public partial class InsertAdvSearchApplicant
    {
        public Result result { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public partial class Result
    {
        public bool dInto { get; set; }
        public string guidKey { get; set; }
    }

    public class GuidRes
    {
        public InsertAdvSearchApplicant insertAdvSearchApplicant { get; set; }
    }

}